using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLAnimeWatch
	{
		public int AWNumber { get; set; }
		public string AnimeName { get; set; }
		public string AnimeUrl { get; set; }
		public bool AnimeAngeschaut { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class MYSQLAnimeWatchController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetAnimeWatchData()
		{
			var animeList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM animewatchdb ORDER BY AnimeUrl ASC", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						animeList.Add(new
						{
							aWNumber = reader["AWNumber"],
							animeName = reader["AnimeName"],
							animeUrl = reader["AnimeUrl"],
							animeAngeschaut = reader["AnimeAngeschaut"],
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
		public IActionResult GetAnimeWatchDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM animewatchdb WHERE AWNumber = @AWNumber", connection);
					cmd.Parameters.AddWithValue("@AWNumber", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							aWNumber = reader["AWNumber"],
							animeName = reader["AnimeName"],
							animeUrl = reader["AnimeUrl"],
							animeAngeschaut = reader["AnimeAngeschaut"],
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
		public IActionResult CreateAnimeCheck([FromBody] MYSQLAnimeWatch newAnime)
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
					var cmd = new MySqlCommand("INSERT INTO animewatchdb (AnimeName, AnimeUrl, AnimeAngeschaut) " +
												"VALUES ( @AnimeName, @AnimeUrl, @AnimeAngeschaut)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					//cmd.Parameters.Add(new OleDbParameter("@", OleDbType.VarWChar) { Value = newManga.MRNumber });
					cmd.Parameters.Add(new MySqlParameter("@AnimeName", MySqlDbType.VarChar) { Value = newAnime.AnimeName });
					cmd.Parameters.Add(new MySqlParameter("@AnimeUrl", MySqlDbType.VarChar) { Value = newAnime.AnimeUrl });
					cmd.Parameters.Add(new MySqlParameter("@AnimeAngeschaut", MySqlDbType.Int16) { Value = newAnime.AnimeAngeschaut });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetAnimeWatchData), new { id = newId }, newAnime);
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
		public IActionResult UpdateAnimeWatch(int id, [FromBody] MYSQLAnimeWatch updatedAnime)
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
					var cmd = new MySqlCommand("UPDATE animewatchdb SET AnimeName = @AnimeName, AnimeUrl = @AnimeUrl, AnimeAngeschaut = @AnimeAngeschaut WHERE AWNumber = @AWNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@AnimeName", updatedAnime.AnimeName);
					cmd.Parameters.AddWithValue("@AnimeUrl", updatedAnime.AnimeUrl);
					cmd.Parameters.AddWithValue("@AnimeAngeschaut", updatedAnime.AnimeAngeschaut);
					cmd.Parameters.AddWithValue("@AWNumber", id);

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
		public IActionResult DeleteAnimeWatch(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM animewatchdb WHERE AWNumber = @AWNumber", connection);
					cmd.Parameters.AddWithValue("@AWNumber", id);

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
