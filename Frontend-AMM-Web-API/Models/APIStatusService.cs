using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend_AMM_Web_API.Models
{
	public class APIStatusService
	{
		public event Action? OnStatusChanged;

		private string _status = "checking"; // "online", "offline", "checking"
		public string Status
		{
			get => _status;
			set
			{
				if (_status != value)
				{
					_status = value;
					OnStatusChanged?.Invoke();
				}
			}
		}

		public List<StatusEntry> Entries { get; } = new();

		public void AddEntry(bool status)
		{
			Entries.Add(new StatusEntry
			{
				Time = DateTime.Now,
				IsOnline = status
			});

			// Liste begrenzen, z. B. auf die letzten 20
			if (Entries.Count > 50)
				Entries.RemoveAt(0);
		}

		public class StatusEntry
		{
			public DateTime Time { get; set; }
			public bool IsOnline { get; set; }
		}
	}
}
