using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	public class ApiHealthCheckService
	{
		private readonly HttpClient _httpClient;
		public bool IsApiAvailable { get; private set; } = false;

		public event Action? OnStatusChanged;

		public ApiHealthCheckService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task CheckApiAsync()
		{
			try
			{
				var response = await _httpClient.GetAsync(URLs.HealthCheckURL);
				var newStatus = response.IsSuccessStatusCode;

				if (newStatus != IsApiAvailable)
				{
					IsApiAvailable = newStatus;
					OnStatusChanged?.Invoke();
				}
			}
			catch
			{
				if (IsApiAvailable)
				{
					IsApiAvailable = false;
					OnStatusChanged?.Invoke();
				}
			}
		}
	}
}

