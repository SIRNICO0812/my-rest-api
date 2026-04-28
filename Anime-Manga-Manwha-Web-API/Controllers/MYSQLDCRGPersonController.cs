using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class MYSQLDCRGPerson
	{
		public int PID { get; set; }
		public string Firstname { get; set; }
		public string Lastname { get; set; }
		public string Job { get; set; }
		public string Alive { get; set; }
		public string? Note { get; set; }

	}



	[Route("api/[controller]")]
	[ApiController]

	public class MYSQLDCRGPersonController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetDCRGPersonData()
		{
			var dcrgList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM dcrgpersondb", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						dcrgList.Add(new
						{
							pId = reader["PID"],
							firstname = reader["Firstname"],
							lastname = reader["Lastname"],
							job = reader["Job"],
							alive = reader["Alive"],
							note = reader["Note"]
						});
					}

					return Ok(dcrgList);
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
		public IActionResult GetDCRGPersonDataById(int id)
		{
			var dcrgList = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM dcrgpersondb WHERE PID = @PID", connection);
					cmd.Parameters.AddWithValue("@PID", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						dcrgList = new
						{
							pId = reader["PID"],
							firstname = reader["Firstname"],
							lastname = reader["Lastname"],
							job = reader["Job"],
							alive = reader["Alive"],
							note = reader["Note"]
						};
						return Ok(dcrgList);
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
		public IActionResult CreateDCRGPersonCheck([FromBody] MYSQLDCRGPerson newDCRGPerson)
		{
			if (newDCRGPerson == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new MySqlCommand("INSERT INTO dcrgpersondb (PID, Firstname, Lastname, Job, Alive, Note) " +
												"VALUES (@PID, @Firstname, @Lastname, @Job, @Alive, @Note)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@PID", MySqlDbType.VarChar) { Value = newDCRGPerson.PID });
					cmd.Parameters.Add(new MySqlParameter("@Firstname", MySqlDbType.VarChar) { Value = newDCRGPerson.Firstname });
					cmd.Parameters.Add(new MySqlParameter("@Lastname", MySqlDbType.VarChar) { Value = newDCRGPerson.Lastname });
					cmd.Parameters.Add(new MySqlParameter("@Job", MySqlDbType.VarChar) { Value = newDCRGPerson.Job });
					cmd.Parameters.Add(new MySqlParameter("@Alive", MySqlDbType.VarChar) { Value = newDCRGPerson.Alive });
					cmd.Parameters.Add(new MySqlParameter("@Note", MySqlDbType.VarChar) { Value = newDCRGPerson.Note });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetDCRGPersonData), new { id = newId }, newDCRGPerson);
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
		public IActionResult UpdateDCRGPersonCheck(int id, [FromBody] MYSQLDCRGPerson updatedDCRGPerson)
		{
			if (updatedDCRGPerson == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("UPDATE dcrgpersondb SET Firstname = @Firstname, Lastname = @Lastname, Job = @Job, Alive = @Alive, Note = @Note WHERE PID = @PID", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@Firstname", updatedDCRGPerson.Firstname);
					cmd.Parameters.AddWithValue("@Lastname", updatedDCRGPerson.Lastname);
					cmd.Parameters.AddWithValue("@Job", updatedDCRGPerson.Job);
					cmd.Parameters.AddWithValue("@Alive", updatedDCRGPerson.Alive);
					cmd.Parameters.AddWithValue("@Note", updatedDCRGPerson.Note);
					cmd.Parameters.AddWithValue("@PID", id);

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
		public IActionResult DeleteDCRGPersonCheck(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM dcrgpersondb WHERE PID = @PID", connection);
					cmd.Parameters.AddWithValue("@PID", id);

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
