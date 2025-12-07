using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigGananciasController : ControllerBase
    {
        //Para la conexion con la base de datos
        private readonly ApplicationDBContext _context;

        public ConfigGananciasController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConfigGanancias>>> GetConfigGanancias()
        {
            try
            {
                var lista = await _context.ConfigGanancias.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener configuraciones: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CrearConfigGanancia(ConfigGanancias config)
        {
            try
            {
                _context.ConfigGanancias.Add(config); 
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Configuración creada correctamente",
                    config
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al crear la configuración: " + ex.Message);
            }
        }

        [HttpPut]
        public async Task<ActionResult> ActualizarConfigGanancia(ConfigGanancias configActualizada)
        {
            try
            {
                var config = await _context.ConfigGanancias
                    .FirstOrDefaultAsync(c => c.IdGanancia == configActualizada.IdGanancia);

                if (config == null)
                    return NotFound("Registro no encontrado");

                config.PorcentajeTaller = configActualizada.PorcentajeTaller;
                config.PorcentajeEmpleado = configActualizada.PorcentajeEmpleado;
                config.EstadoDistribucion = configActualizada.EstadoDistribucion;
                config.FechaConfig = configActualizada.FechaConfig;
                config.IdUser = configActualizada.IdUser;

                await _context.SaveChangesAsync();

                return Ok("Configuración actualizada correctamente");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar la configuración: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarConfigGanancia(int id)
        {
            try
            {
                var config = await _context.ConfigGanancias
                    .FirstOrDefaultAsync(c => c.IdGanancia == id);

                if (config == null)
                    return NotFound("Registro no encontrado");

                _context.ConfigGanancias.Remove(config);
                await _context.SaveChangesAsync();

                return Ok("Registro eliminado correctamente");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al eliminar la configuración: " + ex.Message);
            }
        }
    }
}
