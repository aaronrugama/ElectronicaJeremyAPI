using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.DTOs;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReparacionesController : ControllerBase
    {
        //Para la conexion con la base de datos
        private readonly ApplicationDBContext _context;

        public ReparacionesController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reparacion>>> GetReparaciones()
        {
            try
            {
                var lista = await _context.Reparaciones.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener reparaciones: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reparacion>> GetReparacion(string id)
        {
            var reparacion = await _context.Reparaciones.FindAsync(id);

            if (reparacion == null)
                return NotFound("Reparación no encontrada");

            return Ok(reparacion);
        }

        [HttpPost]
        public async Task<ActionResult> CrearReparacion(ReparacionDTO dto)
        {
            try
            {
                if (string.IsNullOrEmpty(dto.iduser))
                    return BadRequest("Debe enviar el iduser del usuario que registra.");

                var ultimoIDIngreso = await _context.Ingresos
                    .OrderByDescending(i => i.idingreso)
                    .Select(i => i.idingreso)
                    .FirstOrDefaultAsync();

                int nuevoNumeroIngreso = 1;

                if (!string.IsNullOrEmpty(ultimoIDIngreso))
                    nuevoNumeroIngreso = int.Parse(ultimoIDIngreso.Substring(2)) + 1;

                string idIngreso = "IN" + nuevoNumeroIngreso.ToString("D5");

                var ingreso = new Ingreso
                {
                    idingreso = idIngreso,
                    montoingreso = dto.costoreparacion + dto.costorevision,
                    fechaingreso = DateTime.UtcNow,
                    detalleingreso = $"Ingreso por reparación de {dto.nombrecliente}",
                    iduser = dto.iduser
                };

                _context.Ingresos.Add(ingreso);

                var ultimoIDRep = await _context.Reparaciones
                    .OrderByDescending(r => r.idreparacion)
                    .Select(r => r.idreparacion)
                    .FirstOrDefaultAsync();

                int nuevoNumeroRep = 1;

                if (!string.IsNullOrEmpty(ultimoIDRep))
                    nuevoNumeroRep = int.Parse(ultimoIDRep.Substring(2)) + 1;

                string idReparacion = "RE" + nuevoNumeroRep.ToString("D5");

                var rep = new Reparacion
                {
                    idreparacion = idReparacion,
                    nombrecliente = dto.nombrecliente,
                    telcliente = dto.telcliente,
                    marcaequipo = dto.marcaequipo,
                    estadoreparacion = dto.estadoreparacion,
                    costoreparacion = dto.costoreparacion,
                    costorevision = dto.costorevision,
                    idingreso = idIngreso
                };

                rep.fechadiagnostico = DateTime.SpecifyKind(dto.fechadiagnostico, DateTimeKind.Utc);

                if (dto.fechaaprobacion.HasValue)
                    rep.fechaaprobacion = DateTime.SpecifyKind(dto.fechaaprobacion.Value, DateTimeKind.Utc);

                if (dto.fechaentrega.HasValue)
                    rep.fechaentrega = DateTime.SpecifyKind(dto.fechaentrega.Value, DateTimeKind.Utc);

                _context.Reparaciones.Add(rep);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Ingreso y reparación creados correctamente",
                    reparacion = rep,
                    ingreso
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al crear la reparación: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }



        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarReparacion(string id, Reparacion rep)
        {
            rep.idreparacion = id;

            try
            {
                rep.fechadiagnostico = DateTime.SpecifyKind(rep.fechadiagnostico, DateTimeKind.Utc);

                if (rep.fechaaprobacion.HasValue)
                    rep.fechaaprobacion = DateTime.SpecifyKind(rep.fechaaprobacion.Value, DateTimeKind.Utc);

                if (rep.fechaentrega.HasValue)
                    rep.fechaentrega = DateTime.SpecifyKind(rep.fechaentrega.Value, DateTimeKind.Utc);

                _context.Entry(rep).State = EntityState.Modified;

                var ingreso = await _context.Ingresos.FindAsync(rep.idingreso);
                if (ingreso != null)
                {
                    ingreso.montoingreso = rep.costoreparacion + rep.costorevision;
                    ingreso.detalleingreso = $"Ingreso actualizado, reparacion {rep.idreparacion}";
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Reparación e ingreso actualizados correctamente",
                    reparacion = rep,
                    ingreso
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarReparacion(string id)
        {
            var rep = await _context.Reparaciones
                .FirstOrDefaultAsync(r => r.idreparacion == id);

            if (rep == null)
                return NotFound("Reparación no encontrada");

            try
            {
                await _context.Reparaciones
                    .Where(r => r.idreparacion == id)
                    .ExecuteDeleteAsync();

                await _context.Ingresos
                    .Where(i => i.idingreso == rep.idingreso)
                    .ExecuteDeleteAsync();

                return Ok("Reparación e ingreso asociados eliminados correctamente");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al eliminar: " + ex.Message);
            }
        }
    }
}
