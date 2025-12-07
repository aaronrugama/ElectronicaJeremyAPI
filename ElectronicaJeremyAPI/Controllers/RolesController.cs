using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        //Para la conexion con la base de datos
        private readonly ApplicationDBContext _context;

        public RolesController(ApplicationDBContext context)
        {
            _context = context;
        }
        //Metodos HTTP iran aqui

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
        {
            try
            {
                var lista = await _context.Roles.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener los roles: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Rol>> PostRol([FromBody] Rol rol)
        {
            try
            {

                rol.idrol = 0; // Colocamos 0 para auto-generar el ID

                // 2. Validación de nombre vacío
                if (string.IsNullOrWhiteSpace(rol.nombrerol))
                {
                    return BadRequest("El nombre del rol no puede estar vacío.");
                }

                // 3. Validación rol duplicado
                bool existe = await _context.Roles.AnyAsync(r => r.nombrerol == rol.nombrerol);
                if (existe)
                {
                    return Conflict("Ya existe un rol con ese nombre.");
                }

                // 4. Agregar y guardar
                _context.Roles.Add(rol);
                await _context.SaveChangesAsync();

                // 5. Retornar 201 con el ID generado
                return CreatedAtAction(nameof(GetRoles), new { id = rol.idrol }, rol);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al crear el rol: " + ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Rol>> PutRol(int id, [FromBody] Rol rol)
        {
            try
            {
                // Valida si es un rol existente
                var rolExistente = await _context.Roles.FindAsync(id);
                if (rolExistente == null)
                {
                    return NotFound("Rol no encontrado.");
                }

                // Actualiza nombre del rol
                rolExistente.nombrerol = rol.nombrerol;

                await _context.SaveChangesAsync();

                return Ok(rolExistente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al modificar el rol: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            try
            {
                // Busca rol
                var rolExistente = await _context.Roles.FindAsync(id);
                if (rolExistente == null)
                {
                    return NotFound("Rol no encontrado.");
                }

                // Revisa si hay usuarios asignados
                bool tieneUsuarios = await _context.Usuarios.AnyAsync(u => u.idrol == id);
                if (tieneUsuarios)
                {
                    return BadRequest("No se puede eliminar el rol porque tiene usuarios asignados.");
                }

                // Elimina rol
                _context.Roles.Remove(rolExistente);
                await _context.SaveChangesAsync();

                return Ok($"Rol '{rolExistente.nombrerol}' eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al eliminar el rol: " + ex.Message);
            }
        }
    }
}
