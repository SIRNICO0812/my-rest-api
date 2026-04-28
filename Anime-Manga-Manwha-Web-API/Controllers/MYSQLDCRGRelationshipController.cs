using Microsoft.AspNetCore.Mvc;
//using System.Data.OleDb;
using MySql.Data.MySqlClient;

namespace Anime_Manga_Manwha_Web_API.Controllers
{

	public class MYSQLDCRGRelationship
	{
		public int RID { get; set; }
		public int PersonAId { get; set; }
		public int PersonBId { get; set; }
		public string Type { get; set; } // Freund, Feind, Liebespaar etc.
	}


	[Route("api/[controller]")]
	[ApiController]

	public class MYSQLDCRGRelationshipController : ControllerBase
	{
		private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetDCRGRelationshipData()
		{
			var dcrgList = new List<object>();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM dcrgrelationshipdb", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						dcrgList.Add(new
						{	
							rId = reader["RID"],
							personAId = reader["PersonAId"],
							personBId = reader["PersonBId"],
							type = reader["Type"]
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
		public IActionResult GetDCRGRelationshipDataById(int id)
		{
			var manga = new object();

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("SELECT * FROM dcrgrelationshipdb WHERE RID = @RID", connection);
					cmd.Parameters.AddWithValue("@RID", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						manga = new
						{
							rId = reader["RID"],
							personAId = reader["PersonAId"],
							personBId = reader["PersonBId"],
							type = reader["Type"]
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
		public IActionResult CreateDCRGRelationshipCheck([FromBody] MYSQLDCRGRelationship newDCRGRelationship)
		{
			if (newDCRGRelationship == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new MySqlCommand("INSERT INTO dcrgrelationshipdb (RID, PersonAId, PersonBId, Type) " +
												"VALUES (@RID, @PersonAId, @PersonBId, @Type)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new MySqlParameter("@RID", MySqlDbType.VarChar) { Value = newDCRGRelationship.RID });
					cmd.Parameters.Add(new MySqlParameter("@PersonAId", MySqlDbType.Int64) { Value = newDCRGRelationship.PersonAId });
					cmd.Parameters.Add(new MySqlParameter("@PersonBId", MySqlDbType.Int64) { Value = newDCRGRelationship.PersonBId });
					cmd.Parameters.Add(new MySqlParameter("@Type", MySqlDbType.VarChar) { Value = newDCRGRelationship.Type });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new MySqlCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetDCRGRelationshipData), new { id = newId }, newDCRGRelationship);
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
		public IActionResult UpdateDCRGRelationshipCheck(int id, [FromBody] MYSQLDCRGRelationship updatedDCRGRelationship)
		{
			if (updatedDCRGRelationship == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("UPDATE dcrgrelationshipdb SET PersonAId = @PersonAId, PersonBId = @PersonBId, Type = @Type WHERE RID = @RID", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("@PersonAId", updatedDCRGRelationship.PersonAId);
					cmd.Parameters.AddWithValue("@PersonBId", updatedDCRGRelationship.PersonBId);
					cmd.Parameters.AddWithValue("@Type", updatedDCRGRelationship.Type);
					cmd.Parameters.AddWithValue("@RID", id);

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
		public IActionResult DeleteDCRGRelationshipCheck(int id)
		{
			try
			{
				using (var connection = new MySqlConnection(_connectionString))
				{
					connection.Open();
					var cmd = new MySqlCommand("DELETE FROM dcrgrelationshipdb WHERE RID = @RID", connection);
					cmd.Parameters.AddWithValue("@RID", id);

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
