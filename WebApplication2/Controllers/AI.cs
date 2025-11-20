using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class AIController : Controller
    {
        private readonly GeminiN8nService _aiService;

        // Dependency Injection: The service (HttpClient logic) is provided automatically.
        public AIController(GeminiN8nService aiService)
        {
            _aiService = aiService;
        }

        // GET /AI/Index - Displays the initial form.
        [HttpGet]
        public IActionResult Index()
        {
            // Pass the default model to the View
            return View(new ChatViewModel());
        }

        // POST /AI/Ask - Handles the form submission and communicates with n8n.
        [HttpPost]
        [Route("[controller]/Ask")] // Defines the POST route for form submission
        public async Task<IActionResult> Ask(ChatViewModel model)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(model.Question))
            {
                model.Answer = "الرجاء إدخال سؤال.";
                return View("Index", model);
            }

            // 1. Call the service (using HttpClient) to talk to n8n/Gemini
            string aiAnswer = await _aiService.GetAnswerFromAI(model.Question);

            // 2. Update the model with the received answer
            model.Answer = aiAnswer;

            // 3. Return the View, populated with the question and the new answer
            return View("Index", model);
        }
    }
}
