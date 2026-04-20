using Microsoft.AspNetCore.Mvc;
using SwiftMT103Parser.Data;
using SwiftMT103Parser.Parsing;

namespace SwiftMT103Parser.Controllers
{
	[ApiController]
	[Route("api/swift")]
	public class SwiftController : ControllerBase
	{
		private readonly Repository repository;
		private readonly MT103Parser parser;
		private readonly ILogger<SwiftController> logger;

		public SwiftController(Repository _repository, MT103Parser _parser, ILogger<SwiftController> _logger)
		{
			repository = _repository;
			parser = _parser;
			logger = _logger;
		}

		[HttpPost]
		public async Task<IActionResult> Upload(IFormFile file)
		{
			logger.LogInformation($"Received file: {file.FileName}");

			if (file == null || file.Length == 0)
			{
				return BadRequest("No file uploaded!");
			}

			using var stream = file.OpenReadStream();
			using var reader = new StreamReader(stream);
			string content = await reader.ReadToEndAsync();

			var message = parser.Parse(content);
			repository.Save(message);

			logger.LogInformation($"Saved message: {message.TransactionReference}");
			return Ok(message);
		}
	}
}
