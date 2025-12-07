using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.DTOs;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public VentasController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: api/Ventas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentas()
        {
            try
            {
                var ventas = await _context.Venta
                    .Include(v => v.Ingreso)
                    .Include(v => v.DetalleVentas)
                        .ThenInclude(d => d.Producto)
                    .ToListAsync();

                return Ok(ventas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener ventas: {ex.Message}");
            }
        }

        // GET: api/Ventas/especifico
        [HttpGet("{id}")]
        public async Task<ActionResult<Venta>> GetVenta(string id)
        {
            try
            {
                var venta = await _context.Venta
                    .Include(v => v.Ingreso)
                    .Include(v => v.DetalleVentas)
                        .ThenInclude(d => d.Producto)
                    .FirstOrDefaultAsync(v => v.idventa == id);

                if (venta == null)
                {
                    return NotFound($"Venta con ID {id} no encontrada");
                }

                return Ok(venta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener venta: {ex.Message}");
            }
        }

        // POST: api/Ventas
        [HttpPost]
        public async Task<ActionResult<Venta>> PostVenta(VentaDTO ventaDTO)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                var ultimoIngreso = await _context.Ingresos
                    .OrderByDescending(i => i.idingreso)
                    .FirstOrDefaultAsync();

                int numIngreso = 1;
                if (ultimoIngreso != null && ultimoIngreso.idingreso.StartsWith("IN"))
                {
                    string numStr = ultimoIngreso.idingreso.Substring(2);
                    if (int.TryParse(numStr, out int ultimoNum))
                    {
                        numIngreso = ultimoNum + 1;
                    }
                }
                string idIngreso = "IN" + numIngreso.ToString("D5");

                var ultimaVenta = await _context.Venta
                    .OrderByDescending(v => v.idventa)
                    .FirstOrDefaultAsync();

                int numVenta = 1;
                if (ultimaVenta != null && ultimaVenta.idventa.StartsWith("VE"))
                {
                    string numStr = ultimaVenta.idventa.Substring(2);
                    if (int.TryParse(numStr, out int ultimoNum))
                    {
                        numVenta = ultimoNum + 1;
                    }
                }
                string idVenta = "VE" + numVenta.ToString("D5");

                decimal montoTotal = 0;
                var detallesParaGuardar = new List<DetalleVenta>();

                foreach (var detalleDTO in ventaDTO.detalles)
                {
                    // Verificar que el producto exista
                    var producto = await _context.Productos
                        .FindAsync(detalleDTO.idproducto);

                    if (producto == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest($"Producto con ID {detalleDTO.idproducto} no existe");
                    }

                    // Calcular subtotal con precio de BD
                    decimal precioProducto = Math.Round(producto.precioprod, 2);
                    decimal subtotal = Math.Round(detalleDTO.cantidad * precioProducto, 2);
                    montoTotal += subtotal;
                    var detalleVenta = new DetalleVenta
                    {
                        idproducto = detalleDTO.idproducto,
                        idventa = idVenta,
                        cantidad = detalleDTO.cantidad,
                        preciounitario = precioProducto
                    };
                    detallesParaGuardar.Add(detalleVenta);
                }

                var ingreso = new Ingreso
                {
                    idingreso = idIngreso,
                    montoingreso = montoTotal,
                    fechaingreso = DateTime.UtcNow.Date,
                    detalleingreso = ventaDTO.detalleingreso ?? "Venta de productos electrónicos",
                    iduser = ventaDTO.iduser
                };
                _context.Ingresos.Add(ingreso);

                var venta = new Venta
                {
                    idventa = idVenta,
                    idingreso = idIngreso
                };
                _context.Venta.Add(venta);

                _context.DetalleVentas.AddRange(detallesParaGuardar);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetVenta), new { id = idVenta }, venta);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error al crear venta: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenta(string id)
        {
            try
            {
                var venta = await _context.Venta
                    .Include(v => v.Ingreso)
                    .FirstOrDefaultAsync(v => v.idventa == id);

                if (venta == null)
                {
                    return NotFound($"Venta con ID {id} no encontrada");
                }

                var detalles = await _context.DetalleVentas
                    .Where(d => d.idventa == id)
                    .ToListAsync();

                if (detalles.Any())
                {
                    _context.DetalleVentas.RemoveRange(detalles);
                }

                _context.Venta.Remove(venta);

                if (venta.Ingreso != null)
                {
                    _context.Ingresos.Remove(venta.Ingreso);
                }

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar venta: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVenta(string id, [FromQuery] string? detalleingreso = null, [FromQuery] string? iduser = null)
        {
            if (detalleingreso == null && iduser == null)
            {
                return BadRequest("Debe proporcionar detalleingreso o iduser para actualizar");
            }

            var venta = await _context.Venta
                .Include(v => v.Ingreso)
                .FirstOrDefaultAsync(v => v.idventa == id);

            if (venta == null || venta.Ingreso == null)
            {
                return NotFound();
            }

            if (detalleingreso != null) venta.Ingreso.detalleingreso = detalleingreso;
            if (iduser != null) venta.Ingreso.iduser = iduser;

            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}