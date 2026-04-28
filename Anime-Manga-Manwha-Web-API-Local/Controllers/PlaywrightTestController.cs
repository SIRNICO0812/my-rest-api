using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlaywrightController : ControllerBase
{
	[HttpGet("run-playwright-all")]
	public async Task<IActionResult> RunTest1([FromQuery] string browser = "chromium") =>
		await RunPlaywrightTestInternal(browser, "");

	[HttpGet("run-playwright-mc")]
	public Task<IActionResult> RunTest2([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Manga Check VS");

	[HttpGet("run-playwright-ac")]
	public Task<IActionResult> RunTest3([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Anime Check VS");

	[HttpGet("run-playwright-gallup")]
	public Task<IActionResult> RunTest4([FromQuery] string browser = "chromium") =>
		RunPlaywrightTestInternal(browser, "Gallup VS");

	private async Task<IActionResult> RunPlaywrightTestInternal(string browser, string testName)
	{
		var testArg = string.IsNullOrEmpty(testName) ? "" : $"-g \"{testName}\"";
		var arguments = $"/c npx playwright test tests/AMMVS.spec.ts --project={browser} --workers=1 {testArg}";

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
}
