using Microsoft.AspNetCore.Mvc;
using RabbitMQSecondProj.RabbitMq;
using System.Threading.Tasks;

namespace RabbitMQFirstProj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IRabbitMqService _rabbitMqService;

        public MessagesController(IRabbitMqService rabbitMqService)
        {
            _rabbitMqService = rabbitMqService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] string text)
        {
            await _rabbitMqService.SendMessageAsync(text);
            return Ok(new { result = "Сообщение отправлено в очередь" });
        }
    }
}
