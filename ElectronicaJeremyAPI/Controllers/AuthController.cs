using ElectronicaJeremyAPI.Contexts;
using ElectronicaJeremyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NLog;

namespace ElectronicaJeremyAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        private const int limiteIntentos = 3;

        private static readonly Logger logger = LogManager.GetLogger("AuthLogger");

        public AuthController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuarios>> Login(Credenciales credencial)
        {
            try
            {
                logger.Info($"Intento de login: {credencial?.correouser}");

                if (credencial == null || !ModelState.IsValid)
                {
                    logger.Warn("Credenciales inválidas recibidas.");
                    return BadRequest(new { mensaje = "Datos incompletos." });
                }

                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.correouser == credencial.correouser);

                // No existe
                if (usuario == null)
                {
                    logger.Warn($"Usuario NO encontrado: {credencial.correouser}");
                    return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
                }

                // Bloqueado
                if (!usuario.estadouser)
                {
                    logger.Warn($"Usuario bloqueado intenta entrar: {usuario.correouser}");
                    return Unauthorized(new { mensaje = "Usuario bloqueado o inactivo." });
                }

                // Contraseña incorrecta
                if (usuario.contrasenauser != credencial.contrasenauser)
                {
                    usuario.intentosuser++;
                    logger.Warn($"Contraseña incorrecta para {usuario.correouser}. Intento {usuario.intentosuser}");

                    // Límite → bloquear
                    if (usuario.intentosuser >= limiteIntentos)
                    {
                        usuario.estadouser = false;
                        await _context.SaveChangesAsync();

                        logger.Warn($"Usuario BLOQUEADO por intentos fallidos: {usuario.correouser}");

                        return Unauthorized(new { mensaje = "Usuario BLOQUEADO por múltiples intentos." });
                    }

                    await _context.SaveChangesAsync();

                    return Unauthorized(new
                    {
                        mensaje = "Contraseña incorrecta.",
                        intentos_restantes = limiteIntentos - usuario.intentosuser
                    });
                }

                // Login OK → resetear intentos
                usuario.intentosuser = 0;
                await _context.SaveChangesAsync();

                logger.Info($"Login exitoso: {usuario.correouser}");

                // Seguridad
                usuario.contrasenauser = null;

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error inesperado en Auth/login");
                return StatusCode(500, new { mensaje = "Error interno en el servidor." });
            }
        }
    }
}
