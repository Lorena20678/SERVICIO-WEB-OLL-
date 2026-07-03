namespace WebFormulario.Models
{
    public class Productos
    {
        public int id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public double precio { get; set; }
        public int stock { get; set; }
        public string categoria { get; set; } = string.Empty;
    }
}