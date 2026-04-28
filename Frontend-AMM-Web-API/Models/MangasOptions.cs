using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Frontend_AMM_Web_API.Models
{
	internal class MangasOptions
	{
		//MangaCheck
		public class MangaCheck
		{
			public int? mCNumber { get; set; }
			public string? mangaName { get; set; }
			public string? mangaUrl { get; set; }
			public string? mangaChapterArt { get; set; }
			public int? mangaChapterNumber { get; set; }
			public int? mangaChapterUnderNumber { get; set; }
			public string? mangaStatus { get; set; }
		}

		public async Task<List<MangaCheck>> HoleAlleMangaCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.MangaCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<MangaCheck> mangas = JsonSerializer.Deserialize<List<MangaCheck>>(responseBody);
				return mangas;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<MangaCheck>> ZeigeNeueIdAnMangaCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.MangaCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<MangaCheck> manga = JsonSerializer.Deserialize<List<MangaCheck>>(responseBody);
				var newId = manga;
				newId.Select(b => b.mCNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<MangaCheck> HoleMangaCheckById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.MangaCheckURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				MangaCheck manga = JsonSerializer.Deserialize<MangaCheck>(responseBody);
				return manga;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(MangaCheck, string)> GetMangaCheckById(int? IDNumber)
		{
			var Manga = await HoleMangaCheckById(IDNumber);

			if (Manga == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? MCNumber = Manga.mCNumber;
				string? MangaName = Manga.mangaName;
				string? MangaUrl = Manga.mangaUrl;
				string? MangaChapterArt = Manga.mangaChapterArt;
				int? MangaChapterNumber = Manga.mangaChapterNumber;
				int? MangaChapterUnderNumber = Manga.mangaChapterUnderNumber;
				string? MangaStatus = Manga.mangaStatus;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new MangaCheck { }, ausgabe);
			}
		}


		public async Task<string> PostMangaCheck(int? MCNumber, string? MangaName, string? MangaUrl, string? MangaChapterArt, int? MangaChapterNumber, int? MangaChapterUnderNumber, string? MangaStatus)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			MangaCheck newMangaCheck = new MangaCheck { mCNumber = MCNumber, mangaName = MangaName, mangaUrl = MangaUrl, mangaChapterArt = MangaChapterArt, mangaChapterNumber = MangaChapterNumber, mangaChapterUnderNumber = MangaChapterUnderNumber, mangaStatus = MangaStatus };
			string jsonData = JsonSerializer.Serialize(newMangaCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.MangaCheckURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutMangaCheck(int? MCNumber, string? MangaName, string? MangaUrl, string? MangaChapterArt, int? MangaChapterNumber, int? MangaChapterUnderNumber, string? MangaStatus)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			MangaCheck newMangaCheck = new MangaCheck { mCNumber = MCNumber, mangaName = MangaName, mangaUrl = MangaUrl, mangaChapterArt = MangaChapterArt, mangaChapterNumber = MangaChapterNumber, mangaChapterUnderNumber = MangaChapterUnderNumber, mangaStatus = MangaStatus };
			string jsonData = JsonSerializer.Serialize(newMangaCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.MangaCheckURL}/{MCNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MCNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteMangaCheck(int? MCNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.MangaCheckURL}/{MCNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MCNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}

		//MangaReadSorted
		public class MangaRead
		{
			public int? mRNumber { get; set; }
			public string? mangaUrl { get; set; }
			public int? mangaChapterNumber { get; set; }
			public int? mangaChapterUnderNumber { get; set; }
			public string? mangaName { get; set; }
		}

		public async Task<List<MangaRead>> HoleAlleMangaRead()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.MangaReadSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<MangaRead> mangas = JsonSerializer.Deserialize<List<MangaRead>>(responseBody);
				return mangas;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<MangaRead>> ZeigeNeueIdAnMangaRead()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.MangaReadSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<MangaRead> manga = JsonSerializer.Deserialize<List<MangaRead>>(responseBody);
				var newId = manga;
				newId.Select(b => b.mRNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<MangaRead> HoleMangaReadById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.MangaReadSortedURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				MangaRead manga = JsonSerializer.Deserialize<MangaRead>(responseBody);
				return manga;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(MangaRead, string)> GetMangaReadById(int? IDNumber)
		{
			var Manga = await HoleMangaReadById(IDNumber);

			if (Manga == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? MCNumber = Manga.mRNumber;
				string? MangaUrl = Manga.mangaUrl;
				int? MangaChapterNumber = Manga.mangaChapterNumber;
				int? MangaChapterUnderNumber = Manga.mangaChapterUnderNumber;
				string? MangaName = Manga.mangaName;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new MangaRead { }, ausgabe);
			}
		}


		public async Task<string> PostMangaRead(int? MRNumber, string? MangaUrl, int? MangaChapterNumber, int? MangaChapterUnderNumber, string? MangaName)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			MangaRead newMangaRead = new MangaRead { mRNumber = MRNumber, mangaUrl = MangaUrl, mangaChapterNumber = MangaChapterNumber, mangaChapterUnderNumber = MangaChapterUnderNumber, mangaName = MangaName };
			string jsonData = JsonSerializer.Serialize(newMangaRead);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.MangaReadSortedURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostEinkaufBestellung: " + response.StatusCode + " ; " + MRNumber + " , " + MangaUrl + " , " + MangaChapterNumber + " , " + MangaChapterUnderNumber + " , " + MangaName;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutMangaRead(int? MRNumber, string? MangaUrl, int? MangaChapterNumber, int? MangaChapterUnderNumber, string? MangaName)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			MangaRead newMangaRead = new MangaRead { mRNumber = MRNumber, mangaUrl = MangaUrl, mangaChapterNumber = MangaChapterNumber, mangaChapterUnderNumber = MangaChapterUnderNumber, mangaName = MangaName };
			string jsonData = JsonSerializer.Serialize(newMangaRead);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.MangaReadSortedURL}/{MRNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MRNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutEinkaufBestellung: " + response.StatusCode + " ; " + MRNumber + " , " + MangaUrl + " , " + MangaChapterNumber + " , " + MangaChapterUnderNumber + " , " + MangaName;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteMangaRead(int? MRNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.MangaReadSortedURL}/{MRNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MRNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}



		//PlaywrightIdFromTo
		public class PlaywrightIdFromTo
		{
			public int? from { get; set; }
			public int? to { get; set; }
		}
		public async Task<List<PlaywrightIdFromTo>> HoleAllePIDFT()
		{
			HttpClient client = new HttpClient();
			string EinkaufBestellungURL = URLs.PlaywrightURLNumberFromTo;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<PlaywrightIdFromTo> pidft = JsonSerializer.Deserialize<List<PlaywrightIdFromTo>>(responseBody);
				return pidft;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<string> PostPIDFTCheck(int? From, int? To)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			PlaywrightIdFromTo newPIDFTCheck = new PlaywrightIdFromTo { from = From, to = To };
			string jsonData = JsonSerializer.Serialize(newPIDFTCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.PlaywrightURLNumberFromTo}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostEinkaufBestellung: " + response.StatusCode + " ; " + From + " , " + To;
				return OutputGetPostPutDelete;
			}
		}

	}
}
