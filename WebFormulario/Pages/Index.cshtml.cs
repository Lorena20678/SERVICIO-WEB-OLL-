using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using WebFormulario.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace WebFormulario.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiurl;

        public IndexModel(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiurl = config["ApiUrl"] + "/api/productos";
        }

        public List<Productos> Productos { get; set; } = new List<Productos>();

        public async Task OnGetAsync()
        {
            var json = await _httpClient.GetStringAsync(_apiurl);
            Productos = JsonSerializer.Deserialize<List<Productos>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Productos>();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _httpClient.DeleteAsync($"{_apiurl}/{id}");
            return RedirectToPage("Index");
        }
    }
}