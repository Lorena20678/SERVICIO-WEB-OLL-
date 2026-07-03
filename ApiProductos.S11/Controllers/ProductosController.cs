using ApiProductos.S11.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace ApiProductos.S11.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private static List<Producto> _productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop Gamer", Precio = 25000, Stock = 10, Categoria = "Laptops" },
            new Producto { Id = 2, Nombre = "iPhone 15", Precio = 18000, Stock = 20, Categoria = "Celulares" },
            new Producto { Id = 3, Nombre = "SSD 1TB", Precio = 1500, Stock = 50, Categoria = "Componentes" }
        };

        private static int siguienteId = 4;

        [HttpGet]
        public ActionResult Listar()
        {
            return Ok(_productos);
        }


        [HttpGet("{id}")]
        public ActionResult Obtener(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });
            return Ok(producto);
        }


        [HttpPost]
        public ActionResult Crear([FromBody] Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                return BadRequest(new { mensaje = "El nombre del producto es obligatorio" });
            if (producto.Precio <= 0)
                return BadRequest(new { mensaje = "El precio debe ser mayor a cero" });

            producto.Id = siguienteId++;
            _productos.Add(producto);
            return Ok(producto);
        }

 
        [HttpPut("{id}")]
        public ActionResult Actualizar(int id, [FromBody] Producto productoActualizado)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            producto.Nombre = productoActualizado.Nombre;
            producto.Precio = productoActualizado.Precio;
            producto.Stock = productoActualizado.Stock;
            producto.Categoria = productoActualizado.Categoria;

            return Ok(producto);
        }

        [HttpDelete("{id}")]
        public ActionResult Eliminar(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound(new { mensaje = "Producto no encontrado" });

            _productos.Remove(producto);
            return Ok(new { mensaje = "Producto eliminado" });
        }
    }
}