using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLMangaCheck
	{
        public int MCNumber { get; set; }
		public string MangaName { get; set; }
		public string MangaUrl { get; set; }
		public string MangaChapterArt { get; set; }
		public int MangaChapterNumber { get; set; }
		public int MangaChapterUnderNumber { get; set; }
		public string MangaStatus { get; set; }
	}


	[Route("api/[controller]")]
    [ApiController]
    public class MYSQLMangaController : ControllerBase
    {
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
        public IActionResult GetMangaData()
        {
            var mangaList = new List<object>();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    var cmd = new MySqlCommand("SELECT * FROM mangacheckdb ORDER BY mCNumber ASC", connection);
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        mangaList.Add(new
                        {
							mCNumber = reader["MCNumber"],
							mangaName = reader["MangaName"],
							mangaUrl = reader["MangaUrl"],
							mangaChapterArt = reader["MangaChapterArt"],
							mangaChapterNumber = reader["MangaChapterNumber"],
                            mangaChapterUnderNumber = reader["MangaChapterUnderNumber"],
                            mangaStatus = reader["MangaStatus"]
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
        public IActionResult GetMangaDataById(int id)
        {
            var manga = new object();

            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    var cmd = new MySqlCommand("SELECT * FROM mangacheckdb WHERE MCNumber = @MCNumber", connection);
                    cmd.Parameters.AddWithValue("@MCNumber", id);
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        manga = new
                        {
							mCNumber = reader["MCNumber"],
							mangaName = reader["MangaName"],
							mangaUrl = reader["MangaUrl"],
							mangaChapterArt = reader["MangaChapterArt"],
							mangaChapterNumber = reader["MangaChapterNumber"],
							mangaChapterUnderNumber = reader["MangaChapterUnderNumber"],
							mangaStatus = reader["MangaStatus"]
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
		public IActionResult CreateManga([FromBody] MYSQLMangaCheck newManga)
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
					var cmd = new MySqlCommand("INSERT INTO mangacheckdb (MCNumber, MangaName, MangaUrl, MangaChapterArt, MangaChapterNumber, MangaChapterUnderNumber, MangaStatus) " +
											   "VALUES (@MCNumber, @MangaName, @MangaUrl, @MangaChapterArt, @MangaChapterNumber, @MangaChapterUnderNumber, @MangaStatus)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@MCNumber", MySqlDbType.VarChar) { Value = newManga.MCNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaName", MySqlDbType.VarChar) { Value = newManga.MangaName });
					cmd.Parameters.Add(new MySqlParameter("@MangaUrl", MySqlDbType.VarChar) { Value = newManga.MangaUrl });
					cmd.Parameters.Add(new MySqlParameter("@MangaChapterArt", MySqlDbType.VarChar) { Value = newManga.MangaChapterArt });
					cmd.Parameters.Add(new MySqlParameter("@MangaChapterNumber", MySqlDbType.Int64) { Value = newManga.MangaChapterNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaChapterUnderNumber", MySqlDbType.Int64) { Value = newManga.MangaChapterUnderNumber });
					cmd.Parameters.Add(new MySqlParameter("@MangaStatus", MySqlDbType.VarChar) { Value = newManga.MangaStatus });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetMangaData), new { id = newId }, newManga);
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
		public IActionResult UpdateManga(int id, [FromBody] MYSQLMangaCheck updatedManga)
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
					var cmd = new MySqlCommand("UPDATE mangacheckdb SET MangaName = @MangaName, MangaUrl = @MangaUrl, MangaChapterArt = @MangaChapterArt, MangaChapterNumber = @MangaChapterNumber, MangaChapterUnderNumber = @MangaChapterUnderNumber, MangaStatus = @MangaStatus WHERE MCNumber = @MCNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@MangaName", updatedManga.MangaName);
					cmd.Parameters.AddWithValue("@MangaUrl", updatedManga.MangaUrl);
					cmd.Parameters.AddWithValue("@MangaChapterArt", updatedManga.MangaChapterArt);
					cmd.Parameters.AddWithValue("@MangaChapterNumber", updatedManga.MangaChapterNumber);
					cmd.Parameters.AddWithValue("@MangaChapterUnderNumber", updatedManga.MangaChapterUnderNumber);
					cmd.Parameters.AddWithValue("@MangaStatus", updatedManga.MangaStatus);
					cmd.Parameters.AddWithValue("@MCNumber", id);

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
        public IActionResult DeleteManga(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    var cmd = new MySqlCommand("DELETE FROM mangacheckdb WHERE MCNumber = @MCNumber", connection);
                    cmd.Parameters.AddWithValue("@MCNumber", id);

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
