using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace YourApp.Services
{
	public class ProcessManager
	{
		public string PlaywrightFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "C:\\Playwright");
		public string PythonExe { get; init; } = "python"; // oder "python3" / vollen Pfad
		public string XamppStartExe { get; init; } = @"C:\xampp\xampp_start.exe";
		public string XamppStopExe { get; init; } = @"C:\xampp\xampp_stop.exe";
		public string NgrokExe { get; init; } = "ngrok"; // oder voller Pfad
		public string LocalServerUrl { get; init; } = "http://localhost:5046/swagger/index.html";
		public string NgrokUrlToCheck { get; init; } = "http://127.0.0.1:4040/api/tunnels"; // ngrok API
		public string LogFilePath => Path.Combine(PlaywrightFolder, "server_autostart_log.txt");
		public string LogoutFilePath => Path.Combine(PlaywrightFolder, "server_shutdown_log.txt");

		private Process pythonProcess;
		private Process ngrokProcess;
		private Process localProcess;
		private readonly HttpClient http = new();

		public async Task<string> StartPythonScriptAsync(string scriptName, string args = "")
		{
			var scriptPath = Path.Combine(PlaywrightFolder, scriptName);
			if (!File.Exists(scriptPath)) return $"Script not found: {scriptPath}";

			var psi = new ProcessStartInfo
			{
				FileName = PythonExe,
				Arguments = $"\"{scriptPath}\" {args}",
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				WorkingDirectory = PlaywrightFolder,
				CreateNoWindow = true
			};

			var process = Process.Start(psi);
			_ = ReadProcessStreamsToLog(process);
			return $"Started {scriptName} (PID {process?.Id})";
		}

		private async Task ReadProcessStreamsToLog(Process p)
		{
			if (p == null) return;
			var sb = new StringBuilder();
			try
			{
				var outTask = Task.Run(async () =>
				{
					using var sr = p.StandardOutput;
					string line;
					while ((line = await sr.ReadLineAsync()) != null)
					{
						await AppendLogAsync(line);
					}
				});

				var errTask = Task.Run(async () =>
				{
					using var sr = p.StandardError;
					string line;
					while ((line = await sr.ReadLineAsync()) != null)
					{
						await AppendLogAsync("[ERR] " + line);
					}
				});

				await Task.WhenAll(outTask, errTask);
			}
			catch (Exception ex)
			{
				await AppendLogAsync("[EX] " + ex.Message);
			}
		}

		public async Task AppendLogAsync(string text)
		{
			try
			{
				Directory.CreateDirectory(PlaywrightFolder);
				await File.AppendAllTextAsync(LogFilePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {text}{Environment.NewLine}");
			}
			catch { /* ignore logging errors */ }
		}

		public async Task<string> ReadLogAsync()
		{
			try
			{
				if (!File.Exists(LogFilePath)) return "(keine Logdatei gefunden)";
				return await File.ReadAllTextAsync(LogFilePath);
			}
			catch (Exception ex)
			{
				return "(Fehler beim Lesen des Logs) " + ex.Message;
			}
		}

		public async Task<string> ReadLogoutFileAsync()
		{
			try
			{
				if (!File.Exists(LogoutFilePath)) return "(kein logout.txt gefunden)";
				return await File.ReadAllTextAsync(LogoutFilePath);
			}
			catch (Exception ex)
			{
				return "(Fehler beim Lesen logout.txt) " + ex.Message;
			}
		}

		// Beispiel: starte ngrok direkt (alternativ: handle via python scripts)
		public Task<string> StartNgrokAsync(string args = "http 5000")
		{
			try
			{
				var psi = new ProcessStartInfo
				{
					FileName = NgrokExe,
					Arguments = args,
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					WorkingDirectory = PlaywrightFolder,
					CreateNoWindow = true
				};

				ngrokProcess = Process.Start(psi);
				_ = ReadProcessStreamsToLog(ngrokProcess);
				return Task.FromResult($"ngrok gestartet (PID {ngrokProcess?.Id})");
			}
			catch (Exception ex)
			{
				return Task.FromResult("ngrok start error: " + ex.Message);
			}
		}

		public Task<string> StartGitAsync(string args = "http 5000")
		{
			try
			{
				var psi = new ProcessStartInfo
				{
					FileName = NgrokExe,
					Arguments = args,
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					WorkingDirectory = PlaywrightFolder,
					CreateNoWindow = true
				};

				ngrokProcess = Process.Start(psi);
				_ = ReadProcessStreamsToLog(ngrokProcess);
				return Task.FromResult($"git gestartet (PID {ngrokProcess?.Id})");
			}
			catch (Exception ex)
			{
				return Task.FromResult("git start error: " + ex.Message);
			}
		}

		public Task<string> StopNgrokAsync()
		{
			try
			{
				if (ngrokProcess != null && !ngrokProcess.HasExited)
				{
					ngrokProcess.Kill(true);
					return Task.FromResult("ngrok beendet.");
				}
				return Task.FromResult("ngrok nicht aktiv.");
			}
			catch (Exception ex)
			{
				return Task.FromResult("Fehler beim Stoppen von ngrok: " + ex.Message);
			}
		}

		public Task<string> StopGitAsync()
		{
			try
			{
				if (ngrokProcess != null && !ngrokProcess.HasExited)
				{
					ngrokProcess.Kill(true);
					return Task.FromResult("git beendet.");
				}
				return Task.FromResult("git nicht aktiv.");
			}
			catch (Exception ex)
			{
				return Task.FromResult("Fehler beim Stoppen von git: " + ex.Message);
			}
		}

		// Globale Start/Stop (ruft deine Python-Scripts an)
		public async Task<string> StartAllViaPythonAsync()
		{
			await AppendLogAsync(">>> ServerStarter requested");
			var res = await StartPythonScriptAsync("server_starter.py");
			await AppendLogAsync(res);
			return res;
		}

		public async Task<string> StopAllViaPythonAsync()
		{
			await AppendLogAsync(">>> ServerShutdown requested");
			var res = await StartPythonScriptAsync("server_shutdown_with_backup.py");
			await AppendLogAsync(res);
			return res;
		}

		// Statuschecks
		public async Task<bool> IsLocalServerUpAsync()
		{
			try
			{
				using var c = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
				var r = await c.GetAsync(LocalServerUrl);
				return r.IsSuccessStatusCode;
			}
			catch { return false; }
		}

		public async Task<bool> IsNgrokUpAsync()
		{
			try
			{
				using var c = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
				var r = await c.GetAsync(NgrokUrlToCheck);
				return r.IsSuccessStatusCode;
			}
			catch { return false; }
		}

		public async Task<bool> IsGitUpAsync()
		{
			try
			{
				using var c = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
				var r = await c.GetAsync(NgrokUrlToCheck);
				return r.IsSuccessStatusCode;
			}
			catch { return false; }
		}

		public bool IsXamppRunning()
		{
			try
			{
				// simpler check: ist Prozess "xampp" oder "httpd" aktiv?
				var procs = Process.GetProcesses();
				foreach (var p in procs)
				{
					var name = p.ProcessName.ToLowerInvariant();
					if (name.Contains("xampp") || name.Contains("httpd") || name.Contains("mysql")) return true;
				}
			}
			catch { }
			return false;
		}

		// Stoppe lokale services (falls du auf Windows bist)
		public async Task<string> StopAllForceAsync()
		{
			try
			{
				// Beispiel Windows: taskkill
				var psi = new ProcessStartInfo
				{
					FileName = "cmd.exe",
					Arguments = "/C taskkill /F /IM ngrok.exe /T",
					UseShellExecute = false,
					CreateNoWindow = true
				};
				Process.Start(psi);
				// XAMPP stop (falls vorhanden)
				if (File.Exists(XamppStopExe))
				{
					Process.Start(new ProcessStartInfo { FileName = XamppStopExe, UseShellExecute = true });
				}

				await AppendLogAsync("StopAllForce executed.");
				return "StopAllForce executed.";
			}
			catch (Exception ex)
			{
				return "StopAllForce error: " + ex.Message;
			}
		}
	}
}
