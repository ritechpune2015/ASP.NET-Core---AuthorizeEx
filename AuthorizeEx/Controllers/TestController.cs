using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthorizeEx.Controllers
{
	[Authorize]
	public class TestController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
		//[Authorize]
		public IActionResult About() {

			return View();
		}
		
		//[Authorize]
		public IActionResult Contact()
		{
			return View();
		}

		[AllowAnonymous]
		public IActionResult Services()
		{
			return View();
		}
	}
}
