using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        //Para la conxion con la base de datos
        private readonly ApplicationDBContext _context;

        public UsuariosController(ApplicationDBContext context)
        {
            _context = context;
        }

        //Metodos HTTP iran aqui
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuarios>>> GetUsuarios()
        {
            try
            {
                var lista = await _context.Usuarios.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener los usuarios: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuarios>> GetUsuarioById(string id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new { message = "Usuario no encontrado" });
            }

            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuarios>> PostUsuario(Usuarios nuevoUsuario)
        {
            // Valida nombre o el correo
            bool existeNombre = await _context.Usuarios.AnyAsync(u => u.nombreuser == nuevoUsuario.nombreuser);
            bool existeCorreo = await _context.Usuarios.AnyAsync(u => u.correouser == nuevoUsuario.correouser);

            if (existeNombre || existeCorreo)
            {
                return Conflict(new { message = "Nombre o correo ya existe" }); // 409
            }

            // Validar rol existente en la tabla 
            var rolExiste = await _context.Roles.FindAsync(nuevoUsuario.idrol);
            if (rolExiste == null)
            {
                return NotFound(new { message = "Rol no encontrado" }); // 404
            }

            // Agrega usuario
            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuarioById), new { id = nuevoUsuario.iduser }, nuevoUsuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Usuarios>> PutUsuario(string id, [FromBody] Usuarios usuarioActualizado)
        {
            var usuarioExistente = await _context.Usuarios.FindAsync(id);
            if (usuarioExistente == null)
                return NotFound(new { message = "Usuario no encontrado" });

            var rolExiste = await _context.Roles.FindAsync(usuarioActualizado.idrol);
            if (rolExiste == null)
                return NotFound(new { message = "Rol no encontrado" });

            bool nombreDuplicado = await _context.Usuarios
                .AnyAsync(u => u.nombreuser == usuarioActualizado.nombreuser && u.iduser != id);
            bool correoDuplicado = await _context.Usuarios
                .AnyAsync(u => u.correouser == usuarioActualizado.correouser && u.iduser != id);

            if (nombreDuplicado || correoDuplicado)
                return Conflict(new { message = "Nombre o correo ya existe" });

            usuarioExistente.nombreuser = usuarioActualizado.nombreuser;
            usuarioExistente.cedulauser = usuarioActualizado.cedulauser;
            usuarioExistente.direccionuser = usuarioActualizado.direccionuser;
            usuarioExistente.correouser = usuarioActualizado.correouser;
            usuarioExistente.contrasenauser = usuarioActualizado.contrasenauser;
            usuarioExistente.intentosuser = usuarioActualizado.intentosuser;
            usuarioExistente.estadouser = usuarioActualizado.estadouser;
            usuarioExistente.idrol = usuarioActualizado.idrol;

            await _context.SaveChangesAsync();
            return Ok(usuarioExistente);
        }

        [HttpPatch("{id}/estado")]
        public async Task<ActionResult<Usuarios>> PatchUsuarioEstado(string id)
        {
            // Valida si el usuario existe
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound(new { message = "Usuario no encontrado" }); // 404
            }

            // Cambia estado e intentos
            usuario.estadouser = true;    // desbloquear
            usuario.intentosuser = 0;     // resetear intentos

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "Usuario desbloqueado",
                    usuario.iduser,
                    usuario.nombreuser,
                    usuario.estadouser,
                    usuario.intentosuser
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar el estado: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(string id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario eliminado correctamente" });
        }
    }
}
