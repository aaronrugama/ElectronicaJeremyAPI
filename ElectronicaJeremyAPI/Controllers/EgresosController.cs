using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NLog;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EgresosController : ControllerBase
    {
        //Para la conexion con la base de datos
        private readonly ApplicationDBContext _context;
        private static readonly Logger logger = LogManager.GetLogger("Operations");

        public EgresosController(ApplicationDBContext context)
        {
            _context = context;
        }

        //Metodos HTTP iran aqui
        [HttpGet("Listar")]
        public async Task<ActionResult<IEnumerable<object>>> GetEgresos()
        {
            try
            {
                var lista = await _context.Egreso.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener los egresos: " + ex.Message);
            }
        }

        [HttpGet("ListarPorUsuario/{iduser}")]
        public async Task<ActionResult<Egreso>> GetEgresosPorUsuario(string iduser)
        {
            try
            {
                var egresosUsuario = await _context.Egreso
                    .Where(e => e.iduser == iduser)
                    .ToListAsync();
                if (egresosUsuario == null || egresosUsuario.Count == 0)
                {
                    return NotFound("No se encontraron egresos para el usuario especificado.");
                }
                return Ok(egresosUsuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener los egresos del usuario: " + ex.Message);
            }
        }

        [HttpPost("Crear")]
        public async Task<ActionResult<Egreso>> CrearEgreso(EgresoDTO dto)
        {
            try
            {
                var logger = NLog.LogManager.GetLogger("Operations");
                logger.Info("Intentando crear un nuevo egreso...");

                // 1. Generar ID automáticamente
                var ultimoID = await _context.Egreso
                    .OrderByDescending(r => r.idegreso)
                    .Select(r => r.idegreso)
                    .FirstOrDefaultAsync();

                int nuevoNumero = 1;

                if (ultimoID != null)
                {
                    nuevoNumero = int.Parse(ultimoID.Substring(2)) + 1;
                }

                string nuevoID = "EG" + nuevoNumero.ToString("D5");

                // 2. Construir la entidad real
                var nuevoEgreso = new Egreso
                {
                    idegreso = nuevoID,
                    descripcionegreso = dto.descripcionegreso,
                    tipoproveedor = dto.tipoproveedor,
                    montoegreso = dto.montoegreso,
                    fechaegreso = dto.fechaegreso,
                    iduser = dto.iduser
                };

                // 3. Guardar
                _context.Egreso.Add(nuevoEgreso);
                await _context.SaveChangesAsync();

                logger.Info($"Egreso creado correctamente con ID: {nuevoID}");

                return CreatedAtAction(nameof(GetEgresos), new { id = nuevoID }, nuevoEgreso);
            }
            catch (Exception ex)
            {
                var logger = NLog.LogManager.GetLogger("Operations");
                logger.Error(ex, "Error al crear egreso");
                return StatusCode(500, "Error al crear el egreso: " + ex.Message);
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEgreso(string id, Egreso egreso)
        {
            
            try
            {
                logger.Info($"Intento de actualizar el egreso con ID: {id}");
                var egresoExistente = await _context.Egreso.FindAsync(id);

                if (egresoExistente == null)
                {
                    logger.Warn($"Egreso no encontrado para actualizar: {id}");
                    return NotFound("No se encontró el egreso especificado.");
                }

                // Se asigna el ID que viene por parámetro
                egreso.idegreso = id;

                // Actualizar los demás campos
                egresoExistente.descripcionegreso = egreso.descripcionegreso;
                egresoExistente.tipoproveedor = egreso.tipoproveedor;
                egresoExistente.montoegreso = egreso.montoegreso;
                egresoExistente.fechaegreso = egreso.fechaegreso;
                egresoExistente.iduser = egreso.iduser;

                await _context.SaveChangesAsync();

                logger.Info($"Egreso actualizado correctamente: {id}");

                return Ok(new
                {
                    mensaje = "Egreso actualizado correctamente",
                    egreso = egresoExistente
                });
            }
            catch (Exception ex)
            {
                logger.Error($"Error al actualizar el egreso: {id}");
                return StatusCode(500, "Error al actualizar el egreso: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarEgreso(string id)
        {
            try
            {
                logger.Info($"Intentando eliminar el egreso con ID: {id}");

                var egreso = await _context.Egreso.FindAsync(id);

                if (egreso == null)
                {
                    logger.Warn($" No se encontró el egreso con ID: {id}");
                    return NotFound("No se encontró el egreso especificado.");
                }

                _context.Egreso.Remove(egreso);
                await _context.SaveChangesAsync();

                logger.Info($" Egreso eliminado correctamente. ID: {id}");

                return Ok(new
                {
                    mensaje = "Egreso eliminado correctamente",
                    egreso
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, $" Error al eliminar el egreso con ID {id}");
                return StatusCode(500, "Error al eliminar el egreso: " + ex.Message);
            }
        }

    }
}
