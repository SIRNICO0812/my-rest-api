using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLManwhaReadSorted
	{
		public int MWRNumber { get; set; }
		public string ManwhaUrl { get; set; }
		public string ManwhaName { get; set; }
	}


	[Route("api/[controller]")]
	[ApiController]
	public class MYSQLManwhaReadController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetManwhaReadSortedData()
		{
			var manwhaList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM manwhareaddb ORDER BY ManwhaName DESC, ManwhaURL DESC", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						manwhaList.Add(new
						{
							mWRNumber = reader["MWRNumber"],
							manwhaName = reader["ManwhaName"],
							manwhaUrl = reader["ManwhaUrl"]
						});
					}

					return Ok(manwhaList);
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
		public IActionResult GetManwhaReadSortedDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM manwhareaddb WHERE MWRNumber = @MWRNumber", connection);
					cmd.Parameters.AddWithValue("@MWRNumber", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							mWRNumber = reader["MWRNumber"],
							manwhaName = reader["ManwhaName"],
							manwhaUrl = reader["ManwhaUrl"]
						};
						return Ok(manga);
					}

					return NotFound($"Manwha mit der ID {id} wurde nicht gefunden.");
				}
			}
			catch (MySqlException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		[HttpPost]
		public IActionResult CreateManwhaReadSorted([FromBody] MYSQLManwhaReadSorted newManwha)
		{
			if (newManwha == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new MySqlCommand("INSERT INTO manwhareaddb (ManwhaUrl, ManwhaName) " +
												"VALUES (@ManwhaUrl, @ManwhaName)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@ManwhaUrl", MySqlDbType.VarChar) { Value = newManwha.ManwhaUrl });
					cmd.Parameters.Add(new MySqlParameter("@ManwhaName", MySqlDbType.VarChar) { Value = newManwha.ManwhaName });
					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetManwhaReadSortedData), new { id = newId }, newManwha);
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
		public IActionResult UpdateManwhaReadSorted(int id, [FromBody] MYSQLManwhaReadSorted updatedManwha)
		{
			if (updatedManwha == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("UPDATE manwhareaddb SET ManwhaUrl = @ManwhaUrl, ManwhaName = @ManwhaName WHERE MWRNumber = @MWRNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@ManwhaUrl", updatedManwha.ManwhaUrl);
					cmd.Parameters.AddWithValue("@ManwhaName", updatedManwha.ManwhaName);
					cmd.Parameters.AddWithValue("@MWRNumber", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Manwha mit der ID {id} konnte nicht gefunden werden.");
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
		public IActionResult DeleteManwhaReadSorted(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM manwhareaddb WHERE MWRNumber = @MWRNumber", connection);
					cmd.Parameters.AddWithValue("@MWRNumber", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"Manwha mit der ID {id} konnte nicht gefunden werden.");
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
