using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using WebFormulario.Models;

namespace WebFormulario.Pages;

public class IndexModel : PageModel
{
    private readonly HttpClient _httpClient;
    private readonly string _apiurl;

    public IndexModel(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiurl = config["ApiUrl"] + "/api/productos";
    }

    public List<Productos> Productos { get; set; } = new();

    public async Task OnGetAsync()
    {
        var json = await _httpClient.GetStringAsync(_apiurl);
        Productos = JsonSerializer.Deserialize<List<Productos>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _httpClient.DeleteAsync($"{_apiurl}/{id}");
        return RedirectToPage("Index");
    }
}