using AzureFunctionTangyWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace AzureFunctionTangyWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }
        
        public IActionResult Index()
        {
            return View();
        }
                
        //http://localhost:7041/api/OnSalesUploadWriteToQueue

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(SalesRequest salesRequest)
        {
            salesRequest.Id = new Guid().ToString();
            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("http://localhost:7041/api/");
            using(var content = new StringContent(JsonSerializer.Serialize(salesRequest), System.Text.Encoding.UTF8, "application/json"))
            {
                var response = await client.PostAsync("OnSalesUploadWriteToQueue", content);
                if (!response.IsSuccessStatusCode)
                {
                    // Handle error response
                    ModelState.AddModelError(string.Empty, "An error occurred while processing your request.");
                    return View(salesRequest);
                }
                string returnValue= await response.Content.ReadAsStringAsync();
                
            }
            await client.GetAsync("OnSalesUploadWriteToQueue");
            salesRequest.Email = "abc";

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
