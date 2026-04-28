using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLAnimeCheck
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

	public class MYSQLAnimeCheckController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetAnimeCheckData()
		{
			var animeList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM animecheckdb", connection);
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
		public IActionResult GetAnimeCheckDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM animecheckdb WHERE ACNumber = @ACNumber", connection);
					cmd.Parameters.AddWithValue("@ACNumber", id);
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
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		[HttpPost]
		public IActionResult CreateAnimeCheck([FromBody] MYSQLAnimeCheck newAnime)
		{
			if (newAnime == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new MySqlCommand("INSERT INTO animecheckdb (ACNumber, AnimeName, AnimeArt, AnimeStaffel, AnimeFolge, Deutsch) " +
												"VALUES (@ACNumber, @AnimeName, @AnimeArt, @AnimeStaffel, @AnimeFolge, @Deutsch)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@ACNumber", MySqlDbType.VarChar) { Value = newAnime.ACNumber });
					cmd.Parameters.Add(new MySqlParameter("@AnimeName", MySqlDbType.VarChar) { Value = newAnime.AnimeName });
					cmd.Parameters.Add(new MySqlParameter("@AnimeArt", MySqlDbType.VarChar) { Value = newAnime.AnimeArt });
					cmd.Parameters.Add(new MySqlParameter("@AnimeStaffel", MySqlDbType.Int64) { Value = newAnime.AnimeStaffel });
					cmd.Parameters.Add(new MySqlParameter("@AnimeFolge", MySqlDbType.Int64) { Value = newAnime.AnimeFolge });
					cmd.Parameters.Add(new MySqlParameter("@Deutsch", MySqlDbType.Int16) { Value = newAnime.Deutsch });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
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
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		// PUT: api/Manga/{id}
		[HttpPut("{id}")]
		public IActionResult UpdateAnimeCheck(int id, [FromBody] MYSQLAnimeCheck updatedAnime)
		{
			if (updatedAnime == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("UPDATE animecheckdb SET AnimeName = @AnimeName, AnimeArt = @AnimeArt, AnimeStaffel = @AnimeStaffel, AnimeFolge = @AnimeFolge, Deutsch = @Deutsch WHERE ACNumber = @ACNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@AnimeName", updatedAnime.AnimeName);
					cmd.Parameters.AddWithValue("@AnimeArt", updatedAnime.AnimeArt);
					cmd.Parameters.AddWithValue("@AnimeStaffel", updatedAnime.AnimeStaffel);
					cmd.Parameters.AddWithValue("@AnimeFolge", updatedAnime.AnimeFolge);
					cmd.Parameters.AddWithValue("@Deutsch", updatedAnime.Deutsch);
					cmd.Parameters.AddWithValue("@ACNumber", id);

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
			catch (MySqlException ex)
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
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM animecheckdb WHERE ACNumber = @ACNumber", connection);
					cmd.Parameters.AddWithValue("@ACNumber", id);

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
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}
	}	
}
