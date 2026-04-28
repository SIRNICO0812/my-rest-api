using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	internal class ToDosOptions
	{

		public class ToDos
		{
			public int? aufgabenID { get; set; }
			public string? toDo { get; set; }
			public DateOnly? bisWann { get; set; }
			public bool? erledigt { get; set; }
		}

		public async Task<List<ToDos>> HoleAlleToDos()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ToDosURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ToDos> todos = JsonSerializer.Deserialize<List<ToDos>>(responseBody);
				return todos;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<List<ToDos>> ZeigeNeueIdAnToDo()
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			string EinkaufBestellungURL = URLs.ToDosURL;

			HttpResponseMessage response = await client.GetAsync(EinkaufBestellungURL);

			if (response.IsSuccessStatusCode)
			{
				string responseBody = await response.Content.ReadAsStringAsync();
				List<ToDos> todo = JsonSerializer.Deserialize<List<ToDos>>(responseBody);
				var newId = todo;
				newId.Select(b => b.aufgabenID).ToList();
				return newId;
			}
			else
			{
				string output = "\nFehlermeldung: " + response.StatusCode;
				return null;
			}
		}

		public async Task<ToDos> HoleToDoById(int? id)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage GetResponse = await client.GetAsync($"{URLs.ToDosURL}/{id}");

			if (GetResponse.IsSuccessStatusCode)
			{
				var responseBody = await GetResponse.Content.ReadAsStringAsync();
				ToDos todo = JsonSerializer.Deserialize<ToDos>(responseBody);
				return todo;
			}
			else
			{
				string error = "Error TestAPIGET: " + GetResponse.StatusCode;
				return null;
			}
		}

		public async Task<(ToDos, string)> GetToDoById(int? IDNumber)
		{
			var ToDos = await HoleToDoById(IDNumber);

			if (ToDos == null)
			{
				string error = "Die Werte sind Null!";
				return (null, error);
			}
			else
			{
				int? AufgabenID = ToDos.aufgabenID;
				string? ToDo = ToDos.toDo;
				DateOnly? BisWann = ToDos.bisWann;
				bool? Erledigt = ToDos.erledigt;

				string ausgabe = "Der Datensatz wurde hinzugefügt!";
				return (new ToDos { }, ausgabe);
			}
		}


		public async Task<string> PostToDo(int? AufgabenID, string? ToDo, DateOnly? BisWann, bool? Erledigt)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ToDos newToDo = new ToDos { aufgabenID = AufgabenID, toDo = ToDo, bisWann = BisWann, erledigt = Erledigt };
			string jsonData = JsonSerializer.Serialize(newToDo);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PostAsync($"{URLs.ToDosURL}/", content);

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

		public async Task<string> PutToDo(int? AufgabenID, string? ToDo, DateOnly? BisWann, bool? Erledigt)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			ToDos newToDo = new ToDos { aufgabenID = AufgabenID, toDo = ToDo, bisWann = BisWann, erledigt = Erledigt };
			string jsonData = JsonSerializer.Serialize(newToDo);
			var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			HttpResponseMessage response = await client.PutAsync($"{URLs.ToDosURL}/{AufgabenID}", content);

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {AufgabenID} wurde erfolgreich geändert!";
				return OutputGetPostPutDelete;
			}
			else
			{
				string OutputGetPostPutDelete = "Error PutAnimeCheck: " + response.StatusCode;
				return OutputGetPostPutDelete;
			}
		}


		public async Task<string> DeleteToDo(int? AufgabenID)
		{
			HttpClient client = new HttpClient();
			//var token = await SecureStorage.GetAsync("authToken");
			//client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			HttpResponseMessage response = await client.DeleteAsync($"{URLs.ToDosURL}/{AufgabenID}");

			if (response.IsSuccessStatusCode)
			{
				/*var responseBody = await response.Content.ReadAsStringAsync();
				string OutputResult = responseBody;*/
				string OutputGetPostPutDelete = $"Der Datensatz mit der ID {AufgabenID} wurde erfolgreich gelöscht!";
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
