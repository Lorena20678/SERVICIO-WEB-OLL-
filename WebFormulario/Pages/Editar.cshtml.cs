using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
using WebFormulario.Models;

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
    public Productos Producto { get; set; } = new();

    public async Task OnGetAsync(int id)
    {
        var json = await _httpClient.GetStringAsync($"{_apiurl}/{id}");
        Producto = JsonSerializer.Deserialize<Productos>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var json = JsonSerializer.Serialize(Producto);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");
        var respuesta = await _httpClient.PutAsync($"{_apiurl}/{Producto.id}", contenido);

        if (respuesta.IsSuccessStatusCode) return RedirectToPage("Index");
        return Page();
    }
}