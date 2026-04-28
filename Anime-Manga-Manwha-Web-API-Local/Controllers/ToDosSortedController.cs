using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

using System.Text.Json;
using System.Text.Json.Serialization;

public class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
	private const string DateFormat = "yyyy-MM-dd";

	public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var dateString = reader.GetString();
		if (DateOnly.TryParseExact(dateString, DateFormat, out var date))
		{
			return date;
		}

		throw new JsonException($"Invalid date format. Expected format is {DateFormat}.");
	}

	public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToString(DateFormat));
	}
}





namespace Anime_Manga_Manwha_Web_API.Controllers
{

	//MangaRead
	public class ToDos
	{
		public int AufgabenID { get; set; }
		public string ToDo { get; set; }
		public DateOnly BisWann { get; set; }
		public bool? Erledigt { get; set; }
	}

	[Route("api/[controller]")]
	[ApiController]

	public class ToDosSortedController : ControllerBase
	{
		private readonly string _connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\nscha\OneDrive\Playwright\DB-Playwright.accdb";

		// GET: api/Manga
		[HttpGet]
		public IActionResult GetToDoData()
		{
			var todoList = new List<object>();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM ToDosSorted ORDER BY AufgabenID ASC", connection);
					//var cmd = new OleDbCommand("SELECT * FROM ToDosSorted ORDER BY BisWann ASC", connection);
					var reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						todoList.Add(new
						{
							aufgabenID = Convert.ToInt32(reader["AufgabenID"]),
							toDo = reader["ToDo"].ToString(),
							bisWann = DateOnly.FromDateTime(Convert.ToDateTime(reader["BisWann"])),
							erledigt = reader["Erledigt"]
						});
					}

					return Ok(todoList);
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
		public IActionResult GetToDoDataById(int id)
		{
			var todo = new object();

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("SELECT * FROM ToDosSorted WHERE AufgabenID = ?", connection);
					cmd.Parameters.AddWithValue("?", id);
					var reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						todo = new
						{
							AufgabenID = Convert.ToInt32(reader["AufgabenID"]),
							ToDo = reader["ToDo"].ToString(),
							BisWann = DateOnly.FromDateTime(Convert.ToDateTime(reader["BisWann"])),
							erledigt = reader["Erledigt"]
						};
						return Ok(todo);
					}

					return NotFound($"ToDo mit der ID {id} wurde nicht gefunden.");
				}
			}
			catch (OleDbException ex)
			{
				return StatusCode(500, "Ein Fehler ist aufgetreten: " + ex.Message);
			}
		}


		[HttpPost]
		public IActionResult CreateToDo([FromBody] ToDos newToDo)
		{
			if (newToDo == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();

					// Erstellen der SQL-Abfrage für das Einfügen (ohne MCNumber)
					var cmd = new OleDbCommand("INSERT INTO ToDosSorted (ToDo, BisWann, Erledigt) " +
											   "VALUES (?, ?, ?)", connection);

					DateTime dateTime = newToDo.BisWann.ToDateTime(TimeOnly.MinValue);

					// Hinzufügen der Parameter mit expliziten Datentypen
					//cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newManga.MRNumber });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = newToDo.ToDo });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Date) { Value = dateTime });
					cmd.Parameters.Add(new OleDbParameter("?", OleDbType.Boolean) { Value = newToDo.Erledigt });

					// Ausführen der Abfrage, um den Datensatz hinzuzufügen
					cmd.ExecuteNonQuery();

					// Abfrage der zuletzt eingefügten ID (MCNumber wird hier von Access generiert)
					cmd = new OleDbCommand("SELECT @@IDENTITY", connection);
					var newIdObject = cmd.ExecuteScalar(); // Holt die zuletzt eingefügte ID (MCNumber)

					// Umwandeln des Objekts in einen int
					var newId = Convert.ToInt32(newIdObject);

					if (newId >= 0)
					{
						return CreatedAtAction(nameof(GetToDoData), new { id = newId }, newToDo);
					}
					else
					{
						return StatusCode(500, "Fehler beim Erstellen des ToDo-Datensatzes.");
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
		public IActionResult UpdateToDo(int id, [FromBody] ToDos updatedToDo)
		{
			if (updatedToDo == null)
			{
				return BadRequest("Ungültige Daten.");
			}

			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					/*DateTime parsedDate = DateTime.Parse(updatedToDo.BisWann.ToString());
					DateTime cleanDate = parsedDate.ToLocalTime().AddTicks(-(parsedDate.Ticks % TimeSpan.TicksPerSecond));*/
					DateTime dateTime = updatedToDo.BisWann.ToDateTime(TimeOnly.MinValue);

					connection.Open();
					var cmd = new OleDbCommand("UPDATE ToDosSorted SET ToDo = ?, BisWann = ?, Erledigt = ? WHERE AufgabenID = ?", connection);

					// Hier fügst du die Parameter aus dem Request Body ein. Beispiel:
					cmd.Parameters.AddWithValue("?", updatedToDo.ToDo);
					//cmd.Parameters.AddWithValue("?", cleanDate); 
					cmd.Parameters.AddWithValue("?", dateTime);
					cmd.Parameters.AddWithValue("?", updatedToDo.Erledigt);
					cmd.Parameters.AddWithValue("?", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"ToDo mit der ID {id} konnte nicht gefunden werden.");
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
		public IActionResult DeleteToDo(int id)
		{
			try
			{
				using (var connection = new OleDbConnection(_connectionString))
				{
					connection.Open();
					var cmd = new OleDbCommand("DELETE FROM ToDosSorted WHERE AufgabenID = ?", connection);
					cmd.Parameters.AddWithValue("?", id);

					var rowsAffected = cmd.ExecuteNonQuery();

					if (rowsAffected > 0)
					{
						return NoContent(); // Status 204: Erfolgreich, aber keine Inhalte zurückgegeben
					}
					else
					{
						return NotFound($"ToDo mit der ID {id} konnte nicht gefunden werden.");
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
