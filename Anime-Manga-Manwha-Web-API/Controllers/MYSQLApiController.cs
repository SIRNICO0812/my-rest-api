using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Anime_Manga_Manwha_Web_API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class MYSQLHealthCheckController : ControllerBase
	{
		[HttpGet]
		public ActionResult<bool> Get()
		{
			return true; // oder false bzw. throw Exception, um Unerreichbarkeit zu simulieren
		}
	}
}
