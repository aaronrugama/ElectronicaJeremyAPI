using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NLog;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        //Para la conexion con la base de datos
        private readonly ApplicationDBContext _context;
        private static readonly Logger logger = LogManager.GetLogger("Operations");

        public ReportesController(ApplicationDBContext context)
        {
            _context = context;
        }
        //Metodos HTTP iran aqui

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reporte>>> GetReporte()
        {
            logger.Info("Solicitud para obtener todos los reportes recibida.");
            try
            {
                var lista = await _context.Reporte.ToListAsync();
                logger.Info("Se obtuvieron los reportes correctamente.");
                return Ok(lista);
            }
            catch (Exception ex)
            {
                logger.Error("Error al obtener los reportes");
                return StatusCode(500, "Error al obtener reportes: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reporte>> GetReporte(int id)
        {
            logger.Info($"Solicitud para obtener el reporte con ID {id} recibida.");
            try
            {
                var reporte = await _context.Reporte.FindAsync(id);
                if (reporte == null)
                {
                    logger.Warn($"Reporte con ID {id} no encontrado.");
                    return NotFound(new { mensaje = "Reporte no encontrado." });
                }
                logger.Info($"Reporte con ID {id} obtenido correctamente.");
                return Ok(reporte);
            }
            catch (Exception ex)
            {
                logger.Error($"Error al obtener el reporte con ID {id}: {ex.Message}");
                return StatusCode(500, "Error al obtener el reporte: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CrearReporte([FromBody] ReporteDTO reporteDto)
        {
            logger.Info("Solicitud de creación de reporte recibida. Usuario: {IdUser}", reporteDto.IdUser);

            try
            {
                if (reporteDto.FechaInicio > reporteDto.FechaFin)
                {
                    return BadRequest(new
                    {
                        ok = false,
                        message = "La fecha de inicio no puede ser mayor que la fecha final."
                    });
                }

                // NORMALIZAR FECHAS A UTC PERO SOLO LA FECHA (SIN HORA)
                DateTime fechaInicio = DateTime.SpecifyKind(reporteDto.FechaInicio.Date, DateTimeKind.Utc);
                DateTime fechaFin = DateTime.SpecifyKind(reporteDto.FechaFin.Date, DateTimeKind.Utc);

                // OBTENER DISTRIBUCIÓN ACTIVA
                var distribActiva = await _context.ConfigGanancias
                    .Where(c => c.EstadoDistribucion == true)
                    .ToListAsync();

                if (distribActiva.Count == 0)
                {
                    logger.Warn("No hay una distribucion de ganancias activa");
                    return BadRequest(new { ok = false, message = "No existe una distribución activa." });
                }
                if (distribActiva.Count > 1)
                {
                    logger.Warn("Hay multiples distribuciones activas");
                    return BadRequest(new { ok = false, message = "Hay más de una distribución activa." });
                }

                var distrib = distribActiva.First();

                // COMPARACIÓN SOLO POR FECHA (EF CONVIERTE CORRECTO)
                var ingresos = await _context.Ingresos
                    .Where(i => i.fechaingreso.Date >= fechaInicio &&
                                i.fechaingreso.Date <= fechaFin)
                    .ToListAsync();

                var egresos = await _context.Egreso
                    .Where(e => e.fechaegreso.Date >= fechaInicio &&
                                e.fechaegreso.Date <= fechaFin)
                    .ToListAsync();

                // SUMAS
                decimal totalIngresos = ingresos.Sum(i => i.montoingreso);
                decimal totalEgresos = egresos.Sum(e => e.montoegreso);

                decimal gananciaNeta = totalIngresos - totalEgresos;
                if (gananciaNeta < 0) gananciaNeta = 0;

                decimal gananciaTaller = gananciaNeta * (distrib.PorcentajeTaller / 100);
                decimal gananciaEmpleado = gananciaNeta * (distrib.PorcentajeEmpleado / 100);

                var reporte = new Reporte
                {
                    iduser = reporteDto.IdUser,
                    fechainicio = fechaInicio,
                    fechafin = fechaFin,
                    fechareporte = DateTime.UtcNow.Date,
                    fechacreacion = DateTime.UtcNow,
                    totalingreso = totalIngresos,
                    totalegreso = totalEgresos,
                    gananciataller = gananciaTaller,
                    gananciaempleado = gananciaEmpleado
                };

                _context.Reporte.Add(reporte);
                await _context.SaveChangesAsync();
                logger.Info("Reporte creado exitosamente para el usuario: {IdUser}", reporteDto.IdUser);

                return Ok(new
                {
                    ok = true,
                    message = "Reporte creado exitosamente.",
                    data = reporte
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error al crear el reporte.");
                return StatusCode(500, new { ok = false, message = "Ocurrió un error interno." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarReporte(int id)
        {
            logger.Info("Solicitud para eliminar reporte. ID recibido: {id}", id);

            try
            {
                // Buscar el reporte por ID
                var reporte = await _context.Reporte.FindAsync(id);

                if (reporte == null)
                {
                    logger.Warn("Intento de eliminar reporte inexistente. ID: {id}", id);

                    return NotFound(new
                    {
                        ok = false,
                        message = "El reporte no existe."
                    });
                }

                // Eliminar el reporte
                _context.Reporte.Remove(reporte);
                await _context.SaveChangesAsync();

                logger.Info("Reporte eliminado correctamente. ID: {id}", id);

                return Ok(new
                {
                    ok = true,
                    message = "Reporte eliminado exitosamente."
                });
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error al intentar eliminar el reporte. ID: {id}", id);

                return StatusCode(500, new
                {
                    ok = false,
                    message = "Ocurrió un error interno."
                });
            }
        }

    }
}
