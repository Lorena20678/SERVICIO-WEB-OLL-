using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
using WebFormulario.Models;

namespace WebFormulario.Pages;

public class CrearModel : PageModel
{
    private readonly HttpClient _httpClient;
    private readonly string _apiurl;

    public CrearModel(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiurl = config["ApiUrl"] + "/api/productos";
    }

    [BindProperty]
    public Productos Producto { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        var json = JsonSerializer.Serialize(Producto);
        var contenido = new StringContent(json, Encoding.UTF8, "application/json");
        var respuesta = await _httpClient.PostAsync(_apiurl, contenido);

        if (respuesta.IsSuccessStatusCode) return RedirectToPage("Index");
        return Page();
    }
}