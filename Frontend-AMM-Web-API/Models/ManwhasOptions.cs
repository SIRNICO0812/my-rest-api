using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	internal class ManwhasOptions
	{
		//MangaCheck
		public class ManwhaCheck
		{
			public int? manwhaNumber { get; set; }
			public string? manwhaName { get; set; }
			public string? manwhaStatus { get; set; }
			public string? manwhaUrl { get; set; }
		}

		public async Task<List<ManwhaCheck>> HoleAlleManwhaCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ManwhaCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ManwhaCheck> manwhas = JsonSerializer.Deserialize<List<ManwhaCheck>>(responseBody);
				return manwhas;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<ManwhaCheck>> ZeigeNeueIdAnManwhaCheck()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ManwhaCheckURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ManwhaCheck> manwha = JsonSerializer.Deserialize<List<ManwhaCheck>>(responseBody);
				var newId = manwha;
				newId.Select(b => b.manwhaNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<ManwhaCheck> HoleManwhaCheckById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.ManwhaCheckURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				ManwhaCheck manwha = JsonSerializer.Deserialize<ManwhaCheck>(responseBody);
				return manwha;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(ManwhaCheck, string)> GetManwhaCheckById(int? IDNumber)
		{
			var Manwha = await HoleManwhaCheckById(IDNumber);

			if (Manwha == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? ManwhaNumber = Manwha.manwhaNumber;
				string? ManwhaName = Manwha.manwhaName;
				string? ManwhaStatus = Manwha.manwhaStatus;
				string? ManwhaUrl = Manwha.manwhaUrl;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new ManwhaCheck { }, ausgabe);
			}
		}


		public async Task<string> PostManwhaCheck(int? ManwhaNumber, string? ManwhaName, string? ManwhaStatus, string? ManwhaUrl)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ManwhaCheck newManwhaCheck = new ManwhaCheck { manwhaNumber = ManwhaNumber, manwhaName = ManwhaName, manwhaStatus = ManwhaStatus, manwhaUrl = ManwhaUrl };
			string jsonData = JsonSerializer.Serialize(newManwhaCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.ManwhaCheckURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostEinkaufBestellung: " + response.StatusCode + "; " + ManwhaNumber + " , " + ManwhaNumber + " , " + ManwhaStatus + " , " + ManwhaUrl;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutManwhaCheck(int? ManwhaNumber, string? ManwhaName, string? ManwhaStatus, string? ManwhaUrl)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ManwhaCheck newMangaCheck = new ManwhaCheck { manwhaNumber = ManwhaNumber, manwhaName = ManwhaName, manwhaStatus = ManwhaStatus, manwhaUrl = ManwhaUrl };
			string jsonData = JsonSerializer.Serialize(newMangaCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.ManwhaCheckURL}/{ManwhaNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {ManwhaNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteManwhaCheck(int? ManwhaNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.ManwhaCheckURL}/{ManwhaNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {ManwhaNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		//MangaReadSorted
		public class ManwhaRead
		{
			public int? mWRNumber { get; set; }
			public string? manwhaUrl { get; set; }
			public string? manwhaName { get; set; }
		}

		public async Task<List<ManwhaRead>> HoleAlleManwhaRead()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ManwhaReadSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ManwhaRead> mangas = JsonSerializer.Deserialize<List<ManwhaRead>>(responseBody);
				return mangas;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<ManwhaRead>> ZeigeNeueIdAnManwhaRead()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ManwhaReadSortedURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ManwhaRead> manga = JsonSerializer.Deserialize<List<ManwhaRead>>(responseBody);
				var newId = manga;
				newId.Select(b => b.mWRNumber).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<ManwhaRead> HoleManwhaReadById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.ManwhaReadSortedURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				ManwhaRead manga = JsonSerializer.Deserialize<ManwhaRead>(responseBody);
				return manga;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(ManwhaRead, string)> GetMangaReadById(int? IDNumber)
		{
			var Manga = await HoleManwhaReadById(IDNumber);

			if (Manga == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? MWCNumber = Manga.mWRNumber;
				string? ManwhaUrl = Manga.manwhaUrl;
				string? ManwhaName = Manga.manwhaName;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new ManwhaRead { }, ausgabe);
			}
		}


		public async Task<string> PostManwhaRead(int? MWRNumber, string? ManwhaUrl, string? ManwhaName)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ManwhaRead newMangaRead = new ManwhaRead { mWRNumber = MWRNumber, manwhaUrl = ManwhaUrl, manwhaName = ManwhaName };
			string jsonData = JsonSerializer.Serialize(newMangaRead);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.ManwhaReadSortedURL}/", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz wurde erfolgreich hinzugefügt!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PostEinkaufBestellung: " + response.StatusCode + " ; " + MWRNumber + " , " + ManwhaUrl + " , " + ManwhaName;
				return OutputGetPostPutDelete;
			}
		}

		public async Task<string> PutManwhaRead(int? MWRNumber, string? ManwhaUrl, string? ManwhaName)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ManwhaRead newMangaRead = new ManwhaRead { mWRNumber = MWRNumber, manwhaUrl = ManwhaUrl, manwhaName = ManwhaName };
			string jsonData = JsonSerializer.Serialize(newMangaRead);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.ManwhaReadSortedURL}/{MWRNumber}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MWRNumber} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutEinkaufBestellung: " + response.StatusCode + " ; " + MWRNumber + " , " + ManwhaUrl + " , " + ManwhaName;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteManwhaRead(int? MWRNumber)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.ManwhaReadSortedURL}/{MWRNumber}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {MWRNumber} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteEinkaufBestellung: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}
	}
}
