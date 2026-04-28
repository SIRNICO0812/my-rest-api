using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class ManwhaCheck
	{
		public int ManwhaNumber { get; set; }
		public string ManwhaName { get; set; }
		public string ManwhaStatus { get; set; }
		public string ManwhaUrl { get; set; }
	}


	[Route("api/[controller]")]
	[ApiController]
	public class ManwhaCheckController : ControllerBase
	{
		private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nscha\OneDrive\Playwright\DB-Playwright.accdb";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetManwhaCheckData()
		{
			var manwhaList = new List<object>();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM ManwhaCheck ORDER BY ManwhaStatus ASC, ManwhaNumber ASC", connection);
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
		public IActionResult GetManwhaCheckDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM ManwhaCheck WHERE ManwhaNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);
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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		[HttpPost]
		public IActionResult CreateManwhaCheck([FromBody] ManwhaCheck newManwha)
		{
			if (newManwha == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new OleDbCommand("INSERT INTO ManwhaCheck (ManwhaNumber, ManwhaName, ManwhaStatus, ManwhaUrl) " +
												"VALUES (?, ?, ?, ?)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManwha.ManwhaNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManwha.ManwhaName });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManwha.ManwhaStatus });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManwha.ManwhaUrl });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new OleDbCommand("SELECT @@IDENTITY", connection);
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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}

		// PUT: api/Manga/{id}
		[HttpPut("{id}")]
		public IActionResult UpdateManwhaCheck(int id, [FromBody] ManwhaCheck updatedManwha)
		{
			if (updatedManwha == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("UPDATE ManwhaCheck SET ManwhaName = ?, ManwhaStatus = ?, ManwhaUrl = ? WHERE ManwhaNumber = ?", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("?", updatedManwha.ManwhaName);
					cmd.Parameters.AddWithValue("?", updatedManwha.ManwhaStatus);
					cmd.Parameters.AddWithValue("?", updatedManwha.ManwhaUrl);
					cmd.Parameters.AddWithValue("?", id);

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
			catch (OleDbException ex)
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
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("DELETE FROM ManwhaCheck WHERE ManwhaNumber = ?", connection);
					cmd.Parameters.AddWithValue("?", id);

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
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}
	}
}
