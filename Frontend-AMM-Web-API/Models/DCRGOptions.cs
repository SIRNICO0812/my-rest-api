using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	internal class DCRGOptions
	{
		private readonly HttpClient _httpClient;

		// Konstruktor mit Dependency Injection für HttpClient
		public DCRGOptions(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		//DCRGPerson
		public class DCRGPersonCheck
		{
			public int? pId { get; set; }
			public string? firstname { get; set; }
			public string? lastname { get; set; }
			public string? job { get; set; }
			public string? alive { get; set; }
			public string? note { get; set; }

		}

		public async Task<List<DCRGPersonCheck>> HoleAlleDCRGPerson()
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.DCRGPersonURL;

			HttpResponseMessage response = await _httpClient.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<DCRGPersonCheck> anime = JsonSerializer.Deserialize<List<DCRGPersonCheck>>(responseBody);
				return anime;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<DCRGPersonCheck>> ZeigeNeueIdAnDCRGPerson()
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.DCRGPersonURL;

			HttpResponseMessage response = await _httpClient.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<DCRGPersonCheck> anime = JsonSerializer.Deserialize<List<DCRGPersonCheck>>(responseBody);
				var newId = anime;
				newId.Select(b => b.pId).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<DCRGPersonCheck> HoleDCRGPersonById(int? id)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await _httpClient.GetAsync($"{URLs.DCRGPersonURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				DCRGPersonCheck anime = JsonSerializer.Deserialize<DCRGPersonCheck>(responseBody);
				return anime;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(DCRGPersonCheck, string)> GetDCRGPersonById(int? IDNumber)
		{
			var DCRG = await HoleDCRGPersonById(IDNumber);

			if (DCRG == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? PID = DCRG.pId;
				string? Firstname = DCRG.firstname;
				string? Lastname = DCRG.lastname;
				string? Job = DCRG.job;
				string? Alive = DCRG.alive;
				string? Note = DCRG.note;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new DCRGPersonCheck { }, ausgabe);
			}
		}


		public async Task<string> PostDCRGPerson(int? PID, string? Firstname, string? Lastname, string? Job, string? Alive, string? Note)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			DCRGPersonCheck newAnimeCheck = new DCRGPersonCheck { pId = PID, firstname = Firstname, lastname = Lastname, job = Job, alive = Alive, note = Note };
			string jsonData = JsonSerializer.Serialize(newAnimeCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await _httpClient.PostAsync($"{URLs.DCRGPersonURL}/", content);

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

		public async Task<string> PutDCRGPerson(int? PID, string? Firstname, string? Lastname, string? Job, string? Alive, string? Note)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			DCRGPersonCheck newAnimeCheck = new DCRGPersonCheck { pId = PID, firstname = Firstname, lastname = Lastname, job = Job, alive = Alive, note = Note};
			string jsonData = JsonSerializer.Serialize(newAnimeCheck);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await _httpClient.PutAsync($"{URLs.DCRGPersonURL}/{PID}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {PID} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteDCRGPerson(int? PID)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await _httpClient.DeleteAsync($"{URLs.DCRGPersonURL}/{PID}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {PID} wurde erfolgreich gelöscht!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error DeleteAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		//DCRGRelationship
		public class DCRGRelationshipCheck
		{
			public int? rId { get; set; }
			public int? personAId { get; set; }
			public int? personBId { get; set; }
			public string? type { get; set; }
		}

		public async Task<List<DCRGRelationshipCheck>> HoleAlleDCRGRelationship()
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.DCRGRelationshipURL;

			HttpResponseMessage response = await _httpClient.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<DCRGRelationshipCheck> anime = JsonSerializer.Deserialize<List<DCRGRelationshipCheck>>(responseBody);
				return anime;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<DCRGRelationshipCheck>> ZeigeNeueIdAnDCRGRelationship()
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.DCRGRelationshipURL;

			HttpResponseMessage response = await _httpClient.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<DCRGRelationshipCheck> anime = JsonSerializer.Deserialize<List<DCRGRelationshipCheck>>(responseBody);
				var newId = anime;
				newId.Select(b => b.rId).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<DCRGRelationshipCheck> HoleDCRGRelationshipById(int? id)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await _httpClient.GetAsync($"{URLs.DCRGRelationshipURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				DCRGRelationshipCheck anime = JsonSerializer.Deserialize<DCRGRelationshipCheck>(responseBody);
				return anime;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(DCRGRelationshipCheck, string)> GetAnimeWatchById(int? IDNumber)
		{
			var Relationship = await HoleDCRGRelationshipById(IDNumber);

			if (Relationship == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? RID = Relationship.rId;
				int? PersonAId = Relationship.personAId;
				int? PersonBId = Relationship.personBId;
				string? Type = Relationship.type;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new DCRGRelationshipCheck { }, ausgabe);
			}
		}


		public async Task<string> PostDCRGRelationship(int? RID, int? PersonAId, int? PersonBId, string? Type)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			DCRGRelationshipCheck newAnimeWatch = new DCRGRelationshipCheck { rId = RID, personAId = PersonAId, personBId = PersonBId, type = Type };
			string jsonData = JsonSerializer.Serialize(newAnimeWatch);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await _httpClient.PostAsync($"{URLs.DCRGRelationshipURL}/", content);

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

		public async Task<string> PutDCRGRelationship(int? RID, int? PersonAId, int? PersonBId, string? Type)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			DCRGRelationshipCheck newAnimeWatch = new DCRGRelationshipCheck { rId = RID, personAId = PersonAId, personBId = PersonBId, type = Type };
			string jsonData = JsonSerializer.Serialize(newAnimeWatch);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await _httpClient.PutAsync($"{URLs.DCRGRelationshipURL}/{RID}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {RID} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteDCRGRelationship(int? RID)
		{
			//HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await _httpClient.DeleteAsync($"{URLs.DCRGRelationshipURL}/{RID}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {RID} wurde erfolgreich gelöscht!";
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
