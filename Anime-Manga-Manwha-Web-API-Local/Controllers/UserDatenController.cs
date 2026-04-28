using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	public class UserCeck
	{
		public int UserID { get; set; }
		public string Vorname { get; set; }
		public string Nachname { get; set; }
		public string Passwort { get; set; }
		public string EMailAdresse { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class UserDatenController : ControllerBase
	{
		private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nscha\OneDrive\Playwright\DB-Playwright.accdb";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetUserDatenData()
		{
			var userdatenList = new List<object>();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM UserDaten", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						userdatenList.Add(new
						{
							userid = reader["UserID"],
							vornane = reader["Vorname"],
							nachname = reader["Nachname"],
							passwort = reader["Passwort"],
							emailadresse = reader["EMailAdresse"]
						});
					}

					return Ok(userdatenList);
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
		public IActionResult GetUserDatenDataById(int id)
		{
			var userdaten = new object();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM UserDaten WHERE UserID = ?", connection);
					cmd.Parameters.AddWithValue("?", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						userdaten = new
						{
							userid = reader["UserID"],
							vorname = reader["Vorname"],
							nachname = reader["Nachname"],
							passwort = reader["Passwort"],
							emailadresse = reader["EMailAdresse"]
						};
						return Ok(userdaten);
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
		public IActionResult CreateUserDaten([FromBody] UserCeck newUserDaten)
		{
			if (newUserDaten == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new OleDbCommand("INSERT INTO UserDaten (UserID, Vorname, Nachname, Passwort, EMailAdresse) " +
												"VALUES (?, ?, ?, ?, ?)", connection);

					// Hinzufügen der Parameter mit expliziten Datentypen
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newUserDaten.UserID });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newUserDaten.Vorname });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newUserDaten.Nachname });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newUserDaten.Passwort });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newUserDaten.EMailAdresse });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new OleDbCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetUserDatenData), new { id = newId }, newUserDaten);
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
		public IActionResult UpdateUserDaten(int id, [FromBody] UserCeck updatedUserDaten)
		{
			if (updatedUserDaten == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("UPDATE UserDaten SET Vorname = ?, Nachname = ?, Passwort = ?, EMailAdresse = ? WHERE UserID = ?", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("?", updatedUserDaten.Vorname);
					cmd.Parameters.AddWithValue("?", updatedUserDaten.Nachname);
					cmd.Parameters.AddWithValue("?", updatedUserDaten.Passwort);
					cmd.Parameters.AddWithValue("?", updatedUserDaten.EMailAdresse);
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
		public IActionResult DeleteUserDatenk(int id)
		{
			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("DELETE FROM UserDaten WHERE UserID = ?", connection);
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
