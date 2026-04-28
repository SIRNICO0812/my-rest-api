using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	//MangaRead
	public class MangaReadSorted
	{
		public int MRNumber { get; set; }
		public string MangaUrl { get; set; }
		public int MangaChapterNumber { get; set; }
		public int MangaChapterUnderNumber { get; set; }
		public string MangaName { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class MangaReadSortedController : ControllerBase
	{
		private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nscha\OneDrive\Playwright\DB-Playwright.accdb";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetMangaReadSortedData()
		{
			var mangaList = new List<object>();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM MangaReadSorted", connection);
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
			catch (OleDbException ex)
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
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM MangaReadSorted WHERE MRNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);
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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		[HttpPost]
		public IActionResult CreateMangaReadSorted([FromBody] MangaReadSorted newManga)
		{
			if (newManga == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new OleDbCommand("INSERT INTO MangaReadSorted (MangaUrl, MangaChapterNumber, MangaChapterUnderNumber, MangaName) " +
											   "VALUES (?, ?, ?, ?)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					//cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManga.MRNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManga.MangaUrl });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = newManga.MangaChapterNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = newManga.MangaChapterUnderNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManga.MangaName });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new OleDbCommand("SELECT @@IDENTITY", connection);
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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		// PUT: api/Manga/{id}
		[HttpPut("{id}")]
		public IActionResult UpdateMangaReadSorted(int id, [FromBody] MangaReadSorted updatedManga)
		{
			if (updatedManga == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("UPDATE MangaReadSorted SET MangaUrl = ?, MangaChapterNumber = ?, MangaChapterUnderNumber = ?, MangaName = ? WHERE MRNumber = ?", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("?", updatedManga.MangaUrl);
					cmd.Parameters.AddWithValue("?", updatedManga.MangaChapterNumber);
					cmd.Parameters.AddWithValue("?", updatedManga.MangaChapterUnderNumber);
					cmd.Parameters.AddWithValue("?", updatedManga.MangaName);
					cmd.Parameters.AddWithValue("?", id);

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
			catch (OleDbException ex)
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
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("DELETE FROM MangaReadSorted WHERE MRNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);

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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}
	}
}
