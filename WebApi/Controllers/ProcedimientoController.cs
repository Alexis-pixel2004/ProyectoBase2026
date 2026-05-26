using WebApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPI.DAL;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProcedimientoController : ControllerBase
    {
        private EjecutaProcedimiento procedimiento;
        DBSqlServer db;
        public ProcedimientoController(DBSqlServer db)
        {
            procedimiento = new EjecutaProcedimiento(db);
            this.db = db;
        }

        /// <summary>
        /// Permite iniciar sesión en el uso de la API, da como resultado un Token valido. 
        /// </summary>
        /// <param name="credenciales">Credenciales para iniciar sesión.</param>
        /// <returns>Definición de características de un token valido.</returns>
        /// <response code="200">La petición se ha realizado de forma correcta.</response>
        /// <response code="400">Error en la petición, ver el error en la respuesta.</response>
        /// <response code="401">No autorizado, se requiere JWT valido.</response>
        [AllowAnonymous]
        [HttpPost("Auth")]
        public ActionResult<Token> Login([FromBody] Login credenciales)
        {
            var r = db.Login(credenciales);
            if (r)
            {
                var key = Encoding.ASCII.GetBytes(db.jwtKey);
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier, credenciales.NombreDeUsuario)
                };
                DateTime expira = DateTime.UtcNow.AddHours(2);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = expira,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return Ok(new Token()
                {
                    TokenString = tokenHandler.WriteToken(token),
                    Expira = expira,
                    Usuario = credenciales.NombreDeUsuario
                });
            }
            else
            {
                return Forbid();
            }
        }
       
        [HttpPost]
        public ActionResult<Respuesta> EjecutaProcedimiento([FromBody] Peticion peticion)
        {
            var r =procedimiento.EjecutarProcedimiento(peticion);
            if (r.Exito)
            {
                return Ok(r);
            }
            else
            {
                return BadRequest(r);
            }
        } 
    }
}
