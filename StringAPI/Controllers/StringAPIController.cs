using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StringAPI.Controllers
{
	[Route("api/[controller]")]
	//[Route("api/stringapi")]
	[ApiController]
	public class StringAPIController : ControllerBase
	{

		//[HttpGet("next")]
		[HttpGet("{id}")]
		public string GetString(string id)
		{
			return $"Get String Called! with id value {id}";
		}

		[HttpPost]
		public string PostString() {
			return "Post String Called!";
		}

		[HttpPut]
		public string PutString() {
			return "Put String Called!";
		}

		[HttpDelete]
		public string DeleteString() {
			return "Delete String Called!";
		}
	}
}
