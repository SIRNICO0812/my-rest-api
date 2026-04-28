//Lokal
public static class URLsLokal
{
	//Lokaler Anfang der URL
	public const string AnfangURL = $"http://localhost:5046/api";

	//Lokaler Anfang der URL von Docker
	//public const string AnfangURL = $"http://localhost:8080/api";

	//Anime
	public const string AnimeCheckURL = $"{AnfangURL}/AnimeCheck";
	public const string AnimeWatchSortedURL = $"{AnfangURL}/AnimeWatchSorted";


	//Manga
	public const string MangaCheckURL = $"{AnfangURL}/Manga";
	public const string MangaReadSortedURL = $"{AnfangURL}/MangaReadSorted";


	//Manwha
	public const string ManwhaCheckURL = $"{AnfangURL}/ManwhaCheck";


	//ToDos
	public const string ToDosURL = $"{AnfangURL}/ToDosSorted";

	//API´Check
	public const string HealthCheckURL = $"{AnfangURL}/HealthCheck";


	//Standard Path
	public const string StandardPath = @"C:\Playwright";

	//Path test-results
	public const string TestResultsPath = $@"{StandardPath}\test-results";

	//Path
	public const string AMMWAPIPath = $@"{StandardPath}\Anime-Manga-Manwha-Web-API\Anime-Manga-Manwha-Web-API-Local";

	//Playwright
	public const string PlaywrightURLAllRun = $"{AnfangURL}/Playwright/run-playwright-all?browser=chromium";
	public const string PlaywrightURLMCRun = $"{AnfangURL}/Playwright/run-playwright-mc?browser=chromium";
	public const string PlaywrightURLACRun = $"{AnfangURL}/Playwright/run-playwright-ac?browser=chromium";
	public const string PlaywrightURLGaRun = $"{AnfangURL}/Playwright/run-playwright-gallup?browser=chromium";
	public const string PlaywrightURLGetJSON = $"{AnfangURL}/Playwright/get-playwright-json";
}

//Online
public static class URLs
{
	//Lokaler Anfang der URL
	//public const string AnfangURL = $"http://semidangerously-embolismic-mandie.ngrok-free.dev/api";
	public const string AnfangURL = $"http://localhost:5046/api";
	//public const string AnfangURL = $"https://amm-api-7h6b.onrender.com//api";


	//Anime
	public const string AnimeCheckURL = $"{AnfangURL}/MYSQLAnimeCheck";
	public const string AnimeWatchSortedURL = $"{AnfangURL}/MYSQLAnimeWatch";


	//Manga
	public const string MangaCheckURL = $"{AnfangURL}/MYSQLManga";
	public const string MangaReadSortedURL = $"{AnfangURL}/MYSQLMangaRead";


	//Manwha
	public const string ManwhaCheckURL = $"{AnfangURL}/MYSQLManwhaCheck";
	public const string ManwhaReadSortedURL = $"{AnfangURL}/MYSQLManwhaRead";

	//DC
	public const string DCRGPersonURL = $"{AnfangURL}/MYSQLDCRGPerson";
	public const string DCRGRelationshipURL = $"{AnfangURL}/MYSQLDCRGRelationship";


	//ToDos
	public const string ToDosURL = $"{AnfangURL}/MYSQLToDos";

	//UserDaten
	public const string UserDatenURL = $"{AnfangURL}/MYSQLUserDaten";


	//API´Check
	public const string HealthCheckURL = $"{AnfangURL}/MYSQLHealthCheck";


	//Standard Path
	public const string StandardPath = @"C:\Playwright";

	//Path test-results
	public const string TestResultsPath = $@"{StandardPath}\test-results";

	//Path
	public const string AMMWAPIPath = $@"{StandardPath}\Anime-Manga-Manwha-Web-API\Anime-Manga-Manwha-Web-API";

	//Playwright
	public const string PlaywrightURLAllRun = $"{AnfangURL}/MYSQLPlaywright/run-playwright-all?browser=chromium";
	public const string PlaywrightURLMCRun = $"{AnfangURL}/MYSQLPlaywright/run-playwright-mc?browser=chromium";
	public const string PlaywrightURLACRun = $"{AnfangURL}/MYSQLPlaywright/run-playwright-ac?browser=chromium";
	public const string PlaywrightURLGaRun = $"{AnfangURL}/MYSQLPlaywright/run-playwright-gallup?browser=chromium";
	public const string PlaywrightURLMWCRun = $"{AnfangURL}/MYSQLPlaywright/run-playwright-mwc?browser=chromium";

	public const string PlaywrightURLGetJSON = $"{AnfangURL}/MYSQLPlaywright/get-playwright-json";
	public const string PlaywrightURLStartPWR = $"{AnfangURL}/MYSQLPlaywright/start-playwright-run";
	public const string PlaywrightURLCurrentRun = $"{AnfangURL}/MYSQLPlaywright/current-run";
	public const string PlaywrightURLGetStatusR = $"{AnfangURL}/MYSQLPlaywright/get-status-run";
	public const string PlaywrightURLRunTestMC = $"{AnfangURL}/MYSQLPlaywright/run-playwright-test-mc";

	public const string PlaywrightURLNumberFromTo = $"{AnfangURL}/MYSQLPlaywright/playwright-number-from-to";

}
/**/