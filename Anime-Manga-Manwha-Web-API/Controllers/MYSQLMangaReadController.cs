using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	//MangaRead
	public class MYSQLMangaReadSorted
	{
		public int MRNumber { get; set; }
		public string MangaUrl { get; set; }
		public int MangaChapterNumber { get; set; }
		public int MangaChapterUnderNumber { get; set; }
		public string MangaName { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class MYSQLMangaReadController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetMangaReadSortedData()
		{
			var mangaList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM mangareaddb ORDER BY MangaName DESC, MangaChapterNumber DESC, MangaChapterUnderNumber DESC", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						mangaList.Add(new
						{
							mRNumber = reader["MRNumber"],
							mangaUrl = reader["MangaUrl"],
							mangaChapterNumber = reader["MangaChapterNumber"],
							mangaChapterUnderNumber = reader["MangaChapterUnderNumber"],
							mangaName = reader["MangaName"],
						});
					}

					return Ok(mangaList);
				}
			}
			catch (MySqlException ex)
			{
				if (ex.ErrorCode == -2146824582) // Spezifischer Fehlercode für gesperrte DB
				{
					return Conflict("Die Datenbank ist momentan von einem anderen Programm gesperrt. Bitte schließen Sie die Datenbank und versuchen Sie es erneut.");
				}
				else
				{
					// Generelle Fehlerbehandlung
					return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
				}
			}
		}

		// GET: api/Manga/{id}
		[HttpGet("{id}")]
		public IActionResult GetMangaReadSortedDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM mangareaddb WHERE MRNumber = @MRNumber", connection);
					cmd.Parameters.AddWithValue("@MRNumber", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							mRNumber = reader["MRNumber"],
							mangaUrl = reader["MangaUrl"],
							mangaChapterNumber = reader["MangaChapterNumber"],
							mangaChapterUnderNumber = reader["MangaChapterUnderNumber"],
							mangaName = reader["MangaName"],
						};
						return Ok(manga);
					}

					return NotFound($"Manga mit der ID {id} wurde nicht gefunden.");
				}
			}
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		[HttpPost]
		public IActionResult CreateMangaReadSorted([FromBody] MYSQLMangaReadSorted newManga)
		{
			if (newManga == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new MySqlCommand("INSERT INTO mangareaddb (MangaUrl, MangaChapterNumber, MangaChapterUnderNumber, MangaName) " +
											   "VALUES (@MangaUrl, @MangaChapterNumber, @MangaChapterUnderNumber, @MangaName)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					//cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManga.MRNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaUrl", MySqlDbType.VarChar) { Value = newManga.MangaUrl });
					cmd.Parameters.Add(new MySqlParameter("@MangaChapterNumber", MySqlDbType.Int64) { Value = newManga.MangaChapterNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaChapterUnderNumber", MySqlDbType.Int64) { Value = newManga.MangaChapterUnderNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaName", MySqlDbType.VarChar) { Value = newManga.MangaName });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetMangaReadSortedData), new { id = newId }, newManga);
					}
					else
					{
						return StatusCode(500, "Fehler beim Erstellen des Manga-Datensatzes.");
					}

				}
			}
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		// PUT: api/Manga/{id}
		[HttpPut("{id}")]
		public IActionResult UpdateMangaReadSorted(int id, [FromBody] MYSQLMangaReadSorted updatedManga)
		{
			if (updatedManga == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("UPDATE mangareaddb SET MangaUrl = @MangaUrl, MangaChapterNumber = @MangaChapterNumber, MangaChapterUnderNumber = @MangaChapterUnderNumber, MangaName = @MangaName WHERE MRNumber = @MRNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@MangaUrl", updatedManga.MangaUrl);
					cmd.Parameters.AddWithValue("@MangaChapterNumber", updatedManga.MangaChapterNumber);
					cmd.Parameters.AddWithValue("@MangaChapterUnderNumber", updatedManga.MangaChapterUnderNumber);
					cmd.Parameters.AddWithValue("@MangaName", updatedManga.MangaName);
					cmd.Parameters.AddWithValue("@MRNumber", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Manga mit der ID {id} konnte nicht gefunden werden.");
					}
				}
			}
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		// DELETE: api/Manga/{id}
		[HttpDelete("{id}")]
		public IActionResult DeleteMangaReadSorted(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM mangareaddb WHERE MRNumber = @MRNumber", connection);
					cmd.Parameters.AddWithValue("@MRNumber", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Manga mit der ID {id} konnte nicht gefunden werden.");
					}
				}
			}
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}
	}
}
