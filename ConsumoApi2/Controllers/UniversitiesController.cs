using ConsumoApi2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ConsumoApi2.Controllers
{
    public class UniversitiesController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;

        public UniversitiesController(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpFactory.CreateClient("Universities");

            // 👇 Endpoint de la API: trae universidades de Colombia
            var response = await client.GetAsync("search?country=Colombia");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "No se pudo consumir la API de universidades.";
                return View(new List<Universidad>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var universidades = JsonSerializer.Deserialize<List<Universidad>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(universidades);
        }
    }
}

