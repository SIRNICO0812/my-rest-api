using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

[ApiController]
[Route("api/[controller]")]
public class MYSQLPlaywrightController : ControllerBase
{
	[HttpGet("run-playwright-all")]
	public async Task<IActionResult> RunTest1([FromQuery] string browser = "chromium") =>
		await RunPlaywrightTestInternal(browser, "Alle Tests VS");

	[HttpGet("run-playwright-mc")]
	public Task<IActionResult> RunTest2([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Manga Check VS");

	[HttpGet("run-playwright-ac")]
	public Task<IActionResult> RunTest3([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Anime Check VS");

	[HttpGet("run-playwright-gallup")]
	public Task<IActionResult> RunTest4([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Gallup VS");

	[HttpGet("run-playwright-mwc")]
	public Task<IActionResult> RunTest5([FromQuery] string browser = "chromium") =>
	RunPlaywrightTestInternal(browser, "Manwha Check VS");


	private async Task<IActionResult> RunPlaywrightTestInternal(string browser, string testName)
	{
		var testArg = string.IsNullOrEmpty(testName) ? "" : $"-g \"{testName}\"";
		var arguments = $"/c npx playwright test tests/AMMVS-NEW.spec.ts --project={browser} --workers=1 {testArg}";

		var psi = new ProcessStartInfo
		{
			FileName = "cmd.exe",
			Arguments = arguments,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true,
			WorkingDirectory = @"C:\Playwright",
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8
		};

		using var process = new Process { StartInfo = psi };
		process.Start();

		var outputTask = process.StandardOutput.ReadToEndAsync();
		var errorTask = process.StandardError.ReadToEndAsync();

		await process.WaitForExitAsync();

		var rawOutput = await outputTask;
		var rawError = await errorTask;

		var cleanOutput = CleanAnsi(rawOutput);
		var cleanError = CleanAnsi(rawError);

		var jsonPath = Path.Combine(@"C:\Playwright\", "playwright-output.json");
		var json = await System.IO.File.ReadAllTextAsync(jsonPath);

		//string json = "{}"; // default leeres Objekt
		if (System.IO.File.Exists(jsonPath))
		{
			json = await System.IO.File.ReadAllTextAsync(jsonPath);
		}

		var result = new
		{
			Success = true,
			Message = "Datei erfolgreich gelesen!",
			Data = json
		};

		return Ok(new { Output = cleanOutput, Error = cleanError, Result = result });
	}


	// Hier ist die Implementierung von CleanAnsi — füg sie in dieselbe Klasse ein
	private static string CleanAnsi(string input)
	{
		if (string.IsNullOrEmpty(input)) return input;

		// Entfernt ANSI Escape-Sequenzen (Farben, Cursor-Bewegungen etc.)
		var ansiRegex = new Regex(@"\x1B\[[0-?]*[ -/]*[@-~]", RegexOptions.Compiled);
		var cleaned = ansiRegex.Replace(input, string.Empty);

		// Entfernt sonstige Steuerzeichen (non-printable)
		cleaned = Regex.Replace(cleaned, @"[\u0000-\u001F\u007F]+", string.Empty);

		// Optional: mehrere Leerzeilen zusammenfassen
		cleaned = Regex.Replace(cleaned, @"(\r?\n){2,}", "\r\n\r\n");

		// Trim
		return cleaned.Trim();
	}

	[HttpGet("get-playwright-json")]
	public async Task<IActionResult> RunPlaywrightTestJson()
	{
		var jsonPath = @"C:\Playwright\playwright-output.json";
		var json = await System.IO.File.ReadAllTextAsync(jsonPath);
		return Content(json, "application/json");
	}

	private static string? _currentRunId;

	[HttpPost("start-playwright-run")]
	public IActionResult StartTest([FromQuery] string type = "All")
	{
		if (_currentRunId != null)
			return Conflict(new { message = "Ein Test läuft bereits!" });

		string runId = Guid.NewGuid().ToString();
		_currentRunId = runId;

		_ = Task.Run(async () =>
		{
			await PlaywrightService.RunTestAsync(runId, type);
			_currentRunId = null; // freigeben wenn fertig
		});

		return Ok(new { RunId = runId });
	}

	[HttpGet("current-run")]
	public IActionResult GetCurrentRun()
	{
		if (_currentRunId == null)
		{
			return Ok(new
			{
				IsRunning = false,
				RunId = (string?)null,
				StatusCode = 0
			});
		}

		var status = PlaywrightService.GetRunStatus(_currentRunId);

		return Ok(new
		{
			IsRunning = status.StatusCode == 1,
			RunId = _currentRunId,
			StatusCode = status.StatusCode,
			Type = status.Type,
			Output = status.Output
		});
	}


	[HttpGet("get-status-run/{runId}")]
	public IActionResult GetStatus(string runId)
	{
		var status = PlaywrightService.GetRunStatus(runId);
		return Ok(status);
	}


	private readonly string _connectionString = "Server=127.0.0.1;Database=mysqlamm;Uid=root;Pwd=;";

	[HttpGet("playwright-number-from-to")]
	public IActionResult GetPlaywrightNumberFromTo()
	{
		try
		{
			using var connection = new MySqlConnection(_connectionString);
			connection.Open();

			//var cmd = new MySqlCommand("SELECT PFrom, PTo FROM playwrightidfromtodb LIMIT 1", connection);
			var cmd = new MySqlCommand("SELECT PFrom, PTo FROM playwrightidfromtodb LIMIT 1", connection);

			using var reader = cmd.ExecuteReader();

			if (!reader.Read())
				return NotFound(new { message = "Keine Testdaten gefunden." });

			var result = new
			{
				from = reader["PFrom"] != DBNull.Value ? Convert.ToInt32(reader["PFrom"]) : (int?)null,
				to = reader["PTo"] != DBNull.Value ? Convert.ToInt32(reader["PTo"]) : (int?)null
			};

			return Ok(result);
		}
		catch (Exception ex)
		{
			return StatusCode(500, "Fehler: " + ex.Message);
		}
	}

	public class PlaywrightNumberDto
	{
		public int? From { get; set; }
		public int? To { get; set; }
	}

	[HttpPost("playwright-number-from-to")]
	public IActionResult PostPlaywrightNumberFromTo([FromBody] PlaywrightNumberDto dto)
	{
		try
		{
			using var connection = new MySqlConnection(_connectionString);
			connection.Open();

			var cmd = new MySqlCommand(
				@"UPDATE playwrightidfromtodb 
              SET PFrom = @from, PTo = @to
              LIMIT 1", connection);

			cmd.Parameters.AddWithValue("@from", dto.From.HasValue ? dto.From : DBNull.Value);
			cmd.Parameters.AddWithValue("@to", dto.To.HasValue ? dto.To : DBNull.Value);

			cmd.ExecuteNonQuery();

			return Ok(new { message = "Werte aktualisiert" });
		}
		catch (Exception ex)
		{
			return StatusCode(500, "Fehler: " + ex.Message);
		}
	}



	public static class PlaywrightService
	{
		private static readonly Dictionary<string, TestStatus> _runs = new();

		public static async Task RunTestAsync(string runId, string type)
		{
			var controller = new MYSQLPlaywrightController(/* ggf. Parameter für DI */);
			
			// Direkt auf "Running" setzen
			_runs[runId] = new TestStatus
			{
				StatusCode = 1, // 0=nicht gestartet, 1=läuft, 2=fertig
				Type = type
			};

			try
			{
				// Beispiel-Testlauf (hier wird deine echte Methode aufgerufen)
				switch (type)
				{
					case "All":
						await controller.RunPlaywrightTestInternal("chromium", "Alle Tests VS");
						break;
					case "MC":
						await controller.RunPlaywrightTestInternal("chromium", "Manga Check VS");
						break;
					case "AC":
						await controller.RunPlaywrightTestInternal("chromium", "Anime Check VS");
						break;
					case "Gallup":
						await controller.RunPlaywrightTestInternal("chromium", "Gallup VS");
						break;
					case "MWC":
						await controller.RunPlaywrightTestInternal("chromium", "Manwha Check VS");
						break;
					default:
						throw new ArgumentException("Unbekannter Testtyp");
				}

				// Test abgeschlossen: Status = 2 (fertig)
				_runs[runId].StatusCode = 2;
				_runs[runId].Output = $"Testlauf '{type}' erfolgreich abgeschlossen!";
			}
			catch (Exception ex)
			{
				_runs[runId].StatusCode = 2; // trotzdem fertig
				_runs[runId].Output = $"Fehler: {ex.Message}";
			}
		}

		public static TestStatus GetRunStatus(string runId)
		{
			return _runs.ContainsKey(runId)
			? _runs[runId]
			: new TestStatus
			{
				StatusCode = 0, // noch nicht gestartet
				Output = "Kein Test mit dieser ID gefunden."
			};
		}
	}

	public class TestStatus
	{
		public int StatusCode { get; set; } = 0; // 0 = nicht gestartet, 1 = läuft, 2 = fertig
		public string? Output { get; set; }
		public string? Type { get; set; }
	}

	public class PlaywrightNumberRangeFromTo
	{
		public int PFrom { get; set; }
		public int PTo { get; set; }
	}

}
