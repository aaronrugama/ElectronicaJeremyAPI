using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ProductosController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            try
            {
                var productos = await _context.Productos.ToListAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener productos: {ex.Message}");
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(string id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }
                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener producto: {ex.Message}");
            }
        }

        // POST: api/Productos
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var ultimoProducto = await _context.Productos
                    .OrderByDescending(p => p.idproducto)
                    .FirstOrDefaultAsync();

                int nuevoNumero = 1;
                if (ultimoProducto != null && !string.IsNullOrEmpty(ultimoProducto.idproducto))
                {
                    if (ultimoProducto.idproducto.StartsWith("PR"))
                    {
                        string numStr = ultimoProducto.idproducto.Substring(2);
                        if (int.TryParse(numStr, out int ultimoNumero))
                        {
                            nuevoNumero = ultimoNumero + 1;
                        }
                    }
                }

                producto.idproducto = "PR" + nuevoNumero.ToString("D5");

                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProducto), new { id = producto.idproducto }, producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al crear producto: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // PUT: api/Productos/PR00001
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(string id, Producto producto)
        {
            try
            {
                producto.idproducto = id;

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _context.Entry(producto).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al actualizar producto: {ex.Message}");
            }
        }

        // DELETE: api/Productos/PR00001
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(string id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                {
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar producto: {ex.Message}");
            }
        }

        private bool ProductoExists(string id)
        {
            return _context.Productos.Any(e => e.idproducto == id);
        }
    }
}