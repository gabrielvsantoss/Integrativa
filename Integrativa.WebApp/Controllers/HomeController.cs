using Microsoft.AspNetCore.Mvc;
using Z_API;

namespace Integrativa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChatGptService _chatGpt;

        public HomeController(IConfiguration configuration)
        {
            var apiKey = configuration["CHAVE_API"];
            _chatGpt = new ChatGptService(apiKey);
        }

        // Exibe a view
        public IActionResult Index()
        {
            return View();
        }

        // Endpoint chamado via AJAX pelo chat
        [HttpPost]
        public async Task<IActionResult> EnviarMensagem([FromBody] MensagemRequest request)
        {
            var resposta = await _chatGpt.EnviarMensagemAsync(request.Texto);
            return Ok(new { resposta });
        }
    }

    public class MensagemRequest
    {
        public string Texto { get; set; }
    }
}

