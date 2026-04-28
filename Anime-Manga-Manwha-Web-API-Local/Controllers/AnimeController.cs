using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class AnimeCheck
	{
		public int ACNumber { get; set; }
		public string AnimeName { get; set; }
		public string AnimeArt { get; set; }
		public int AnimeStaffel { get; set; }
		public int AnimeFolge { get; set; }
		public bool Deutsch { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class AnimeCheckController : ControllerBase
	{
		private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nscha\OneDrive\Playwright\DB-Playwright.accdb";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetAnimeCheckData()
		{
			var animeList = new List<object>();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM AnimeCheck", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						animeList.Add(new
						{
							aCNumber = reader["ACNumber"],
							animeName = reader["AnimeName"],
							animeArt = reader["AnimeArt"],
							animeStaffel = reader["AnimeStaffel"],
							animeFolge = reader["AnimeFolge"],
							deutsch = reader["deutsch"]
						});
					}

					return Ok(animeList);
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
		public IActionResult GetAnimeCheckDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM AnimeCheck WHERE ACNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							aCNumber = reader["ACNumber"],
							animeName = reader["AnimeName"],
							animeArt = reader["AnimeArt"],
							animeStaffel = reader["AnimeStaffel"],
							animeFolge = reader["AnimeFolge"],
							deutsch = reader["deutsch"]
						};
						return Ok(manga);
					}

					return NotFound($"Anime mit der ID {id} wurde nicht gefunden.");
				}
			}
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		[HttpPost]
		public IActionResult CreateAnimeCheck([FromBody] AnimeCheck newAnime)
		{
			if (newAnime == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new OleDbCommand("INSERT INTO AnimeCheck (ACNumber, AnimeName, AnimeArt, AnimeStaffel, AnimeFolge, Deutsch) " +
												"VALUES (?, ?, ?, ?, ?, ?)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newAnime.ACNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newAnime.AnimeName });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newAnime.AnimeArt });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = newAnime.AnimeStaffel });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = newAnime.AnimeFolge });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Boolean) { Value = newAnime.Deutsch });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new OleDbCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetAnimeCheckData), new { id = newId }, newAnime);
					}
					else
					{
						return StatusCode(500, "Fehler beim Erstellen des Anime-Datensatzes.");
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
		public IActionResult UpdateAnimeCheck(int id, [FromBody] AnimeCheck updatedAnime)
		{
			if (updatedAnime == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("UPDATE AnimeCheck SET AnimeName = ?, AnimeArt = ?, AnimeStaffel = ?, AnimeFolge = ?, Deutsch = ? WHERE ACNumber = ?", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("?", updatedAnime.AnimeName);
					cmd.Parameters.AddWithValue("?", updatedAnime.AnimeArt);
					cmd.Parameters.AddWithValue("?", updatedAnime.AnimeStaffel);
					cmd.Parameters.AddWithValue("?", updatedAnime.AnimeFolge);
					cmd.Parameters.AddWithValue("?", updatedAnime.Deutsch);
					cmd.Parameters.AddWithValue("?", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Anime mit der ID {id} konnte nicht gefunden werden.");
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
		public IActionResult DeleteAnimeCheck(int id)
		{
			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("DELETE FROM AnimeCheck WHERE ACNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Anime mit der ID {id} konnte nicht gefunden werden.");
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
