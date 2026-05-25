using Microsoft.AspNetCore.Mvc;
using MailAutomationApp.Models;
using MailAutomationApp.Services;
using System.Text.Json;

namespace MailAutomationApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MailController : ControllerBase
    {
        private readonly EmailService _emailService;
        private readonly IWebHostEnvironment _environment;

        public MailController(
            EmailService emailService,
            IWebHostEnvironment environment)
        {
            _emailService = emailService;
            _environment = environment;
        }

        [HttpGet("recipients")]
        public IActionResult GetRecipients()
        {
            var path = Path.Combine(
                _environment.ContentRootPath,
                "Data",
                "recipients.json"
            );

            // Read the JSON string from the file
            var json = System.IO.File.ReadAllText(path);

            // Configure serializer to map lowercase JSON keys to PascalCase C# properties
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Deserialize using the case-insensitive options
            var recipients = JsonSerializer.Deserialize<List<Recipient>>(json, options);

            return Ok(recipients);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail(
            [FromBody] EmailRequest request)
        {
            try
            {
                await _emailService.SendEmail(request);

                return Ok(new
                {
                    message = "Email Sent Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}