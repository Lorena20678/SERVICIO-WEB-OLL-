using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WebFormulario.Models;
using Microsoft.Extensions.Configuration;

namespace WebFormulario.Pages
{
    public class EditarModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiurl;

        public EditarModel(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiurl = config["ApiUrl"] + "/api/productos";
        }

        [BindProperty]
        public Productos Producto { get; set; } = new Productos();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var json = await _httpClient.GetStringAsync($"{_apiurl}/{id}");
            Producto = JsonSerializer.Deserialize<Productos>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (Producto == null) return RedirectToPage("Index");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var json = JsonSerializer.Serialize(Producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_apiurl}/{Producto.id}", content);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("Index");
            }
            return Page();
        }
    }
}