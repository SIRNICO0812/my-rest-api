using Frontend_AMM_Web_API.Models;
using Microsoft.Extensions.Logging;
using YourApp.Services;

namespace Frontend_AMM_Web_API
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				});

			builder.Services.AddSingleton<APIStatusService>();
			builder.Services.AddSingleton<HttpClient>();      // nur ein HttpClient für die ganze App
			builder.Services.AddSingleton<DCRGOptions>();    // DCRGOptions wird HttpClient per DI bekommen

			builder.Services.AddMauiBlazorWebView();
			//Das brauch ich um die api zu testen ohne das es abstürzt
			//builder.Services.AddScoped(sp => new HttpClient());
			builder.Services.AddScoped(sp => new HttpClient
			{
				BaseAddress = new Uri(URLs.AnfangURL )
			});

			// Hier fügst du deinen Service hinzu 👇
			builder.Services.AddSingleton<ProcessManager>();
#if DEBUG
			builder.Services.AddBlazorWebViewDeveloperTools();
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
