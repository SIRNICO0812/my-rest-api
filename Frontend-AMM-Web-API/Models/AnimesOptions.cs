using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	internal class AnimesOptions
	{
		//AnimeCheck
		public class AnimeCheck
		{
			public int? aCNumber { get; set; }
			public string? animeName { get; set; }
			public string? animeArt { get; set; }
			public int? animeStaffel { get; set; }
			public int? animeFolge { get; set; }
			public bool? deutsch { get; set; }
		}

		public async Task<List<AnimeCheck>> HoleAlleAnimeCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.AnimeCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<AnimeCheck> anime = JsonSerializer.Deserialize<List<AnimeCheck>>(responseBody);
				return anime;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<AnimeCheck>> ZeigeNeueIdAnAnimeCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.AnimeCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<AnimeCheck> anime = JsonSerializer.Deserialize<List<AnimeCheck>>(responseBody);
				var newId = anime;
				newId.Select(b => b.aCNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<AnimeCheck> HoleAnimeCheckById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.AnimeCheckURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				AnimeCheck anime = JsonSerializer.Deserialize<AnimeCheck>(responseBody);
				return anime;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(AnimeCheck, string)> GetAnimeCheckById(int? IDNumber)
		{
			var Anime = await HoleAnimeCheckById(IDNumber);

			if (Anime == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? ACNumber = Anime.aCNumber;
				string? AnimeName = Anime.animeName;
				string? AnimeArt = Anime.animeArt;
				int? AnimeStaffel = Anime.animeStaffel;
				int? AnimeFolge = Anime.animeFolge;
				bool? Deutsch = Anime.deutsch;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new AnimeCheck { }, ausgabe);
			}
		}


		public async Task<string> PostAnimeCheck(int? ACNumber, string? AnimeName, string? AnimeArt, int? AnimeStaffel, int? AnimeFolge, bool? Deutsch)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			AnimeCheck newAnimeCheck = new AnimeCheck { aCNumber = ACNumber, animeName = AnimeName, animeArt = AnimeArt, animeFolge = AnimeFolge, animeStaffel = AnimeStaffel, deutsch = Deutsch };
			string jsonData = JsonSerializer.Serialize(newAnimeCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.AnimeCheckURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutAnimeCheck(int? ACNumber, string? AnimeName, string? AnimeArt, int? AnimeStaffel, int? AnimeFolge, bool? Deutsch)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			AnimeCheck newAnimeCheck = new AnimeCheck { aCNumber = ACNumber, animeName = AnimeName, animeArt = AnimeArt, animeFolge = AnimeFolge, animeStaffel = AnimeStaffel, deutsch = Deutsch };
			string jsonData = JsonSerializer.Serialize(newAnimeCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.AnimeCheckURL}/{ACNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {ACNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteAnimeCheck(int? ACNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.AnimeCheckURL}/{ACNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {ACNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		//AnimeWatch
		public class AnimeWatch
		{
			public int? aWNumber { get; set; }
			public string? animeName { get; set; }
			public string? animeUrl { get; set; }
			public bool? animeAngeschaut { get; set; }
		}

		public async Task<List<AnimeWatch>> HoleAlleAnimeWatch()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.AnimeWatchSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<AnimeWatch> anime = JsonSerializer.Deserialize<List<AnimeWatch>>(responseBody);
				return anime;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<AnimeWatch>> ZeigeNeueIdAnAnimeWatch()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.AnimeWatchSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<AnimeWatch> anime = JsonSerializer.Deserialize<List<AnimeWatch>>(responseBody);
				var newId = anime;
				newId.Select(b => b.aWNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<AnimeWatch> HoleAnimeWatchById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.AnimeWatchSortedURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				AnimeWatch anime = JsonSerializer.Deserialize<AnimeWatch>(responseBody);
				return anime;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(AnimeWatch, string)> GetAnimeWatchById(int? IDNumber)
		{
			var Anime = await HoleAnimeWatchById(IDNumber);

			if (Anime == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? AWNumber = Anime.aWNumber;
				string? AnimeName = Anime.animeName;
				string? AnimeUrl = Anime.animeUrl;
				bool? AnimeAngeschaut = Anime.animeAngeschaut;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new AnimeWatch { }, ausgabe);
			}
		}


		public async Task<string> PostAnimeWatch(int? AWNumber, string? AnimeName, string? AnimeUrl, bool? AnimeAngeschaut)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			AnimeWatch newAnimeWatch = new AnimeWatch { aWNumber = AWNumber, animeName = AnimeName, animeUrl = AnimeUrl, animeAngeschaut = AnimeAngeschaut };
			string jsonData = JsonSerializer.Serialize(newAnimeWatch);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.AnimeWatchSortedURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				//string OutputGetPostPutDelete = "Error PostAnimeCheck: " + response.StatusCode + "; " + AWNumber + " , " + AnimeName + " , " + AnimeUrl + " , " + AnimeAngeschaut;
				string OutputGetPostPutDelete = "Error PostAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutAnimeWatch(int? AWNumber, string? AnimeName, string? AnimeUrl, bool? AnimeAngeschaut)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			AnimeWatch newAnimeWatch = new AnimeWatch { aWNumber = AWNumber, animeName = AnimeName, animeUrl = AnimeUrl, animeAngeschaut = AnimeAngeschaut };
			string jsonData = JsonSerializer.Serialize(newAnimeWatch);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.AnimeWatchSortedURL}/{AWNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {AWNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteAnimeWatch(int? AWNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.AnimeWatchSortedURL}/{AWNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {AWNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}
	}
}
