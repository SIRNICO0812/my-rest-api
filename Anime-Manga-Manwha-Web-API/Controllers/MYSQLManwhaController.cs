using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLManwhaCheck
	{
		public int ManwhaNumber { get; set; }
		public string ManwhaName { get; set; }
		public string ManwhaStatus { get; set; }
		public string ManwhaUrl { get; set; }
	}


	[Route("api/[controller]")]
	[ApiController]
	public class MYSQLManwhaCheckController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetManwhaCheckData()
		{
			var manwhaList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM manwhacheckdb ORDER BY ManwhaStatus ASC, ManwhaNumber ASC", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						manwhaList.Add(new
						{
							manwhaNumber = reader["ManwhaNumber"],
							manwhaName = reader["ManwhaName"],
							manwhaStatus = reader["ManwhaStatus"],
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
		public IActionResult GetManwhaCheckDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM manwhacheckdb WHERE ManwhaNumber = @ManwhaNumber", connection);
					cmd.Parameters.AddWithValue("@ManwhaNumber", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							manwhaNumber = reader["ManwhaNumber"],
							manwhaName = reader["ManwhaName"],
							manwhaStatus = reader["ManwhaStatus"],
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
		public IActionResult CreateManwhaCheck([FromBody] MYSQLManwhaCheck newManwha)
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
					var cmd = new MySqlCommand("INSERT INTO manwhacheckdb (ManwhaNumber, ManwhaName, ManwhaStatus, ManwhaUrl) " +
												"VALUES (@ManwhaNumber, @ManwhaName, @ManwhaStatus, @ManwhaUrl)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@ManwhaNumber", MySqlDbType.VarChar) { Value = newManwha.ManwhaNumber });
					cmd.Parameters.Add(new MySqlParameter("@ManwhaName", MySqlDbType.VarChar) { Value = newManwha.ManwhaName });
					cmd.Parameters.Add(new MySqlParameter("@ManwhaStatus", MySqlDbType.VarChar) { Value = newManwha.ManwhaStatus });
					cmd.Parameters.Add(new MySqlParameter("@ManwhaUrl", MySqlDbType.VarChar) { Value = newManwha.ManwhaUrl });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetManwhaCheckData), new { id = newId }, newManwha);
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
		public IActionResult UpdateManwhaCheck(int id, [FromBody] MYSQLManwhaCheck updatedManwha)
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
					var cmd = new MySqlCommand("UPDATE manwhacheckdb SET ManwhaName = @ManwhaName, ManwhaStatus = @ManwhaStatus, ManwhaUrl = @ManwhaUrl WHERE ManwhaNumber = @ManwhaNumber", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@ManwhaName", updatedManwha.ManwhaName);
					cmd.Parameters.AddWithValue("@ManwhaStatus", updatedManwha.ManwhaStatus);
					cmd.Parameters.AddWithValue("@ManwhaUrl", updatedManwha.ManwhaUrl);
					cmd.Parameters.AddWithValue("@ManwhaNumber", id);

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
		public IActionResult DeleteManwhaCheck(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM manwhacheckdb WHERE ManwhaNumber = @ManwhaNumber", connection);
					cmd.Parameters.AddWithValue("@ManwhaNumber", id);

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
