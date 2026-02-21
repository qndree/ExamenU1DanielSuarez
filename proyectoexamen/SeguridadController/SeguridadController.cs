using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using proyectoexamen.SeguridadEntity;

namespace proyectoexamen.SeguridadController
{
    [Route("api/seguridad")]
    [ApiController]
    public class SeguridadController : ControllerBase
    {
        // La ruta a introducir es : POST /api/seguridad/validar-password
        [HttpPost("validar-password")]
        public IActionResult ValidarPassword(PasswordEntity request)
        {
            if (request == null || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { Message = "Debe enviar un JSON con la propiedad (password)." });
            }

            // Usa las anotaciones del objeto para obtener mensajes de validación
            ValidationContext context = new ValidationContext(request);
            List<ValidationResult> validationResults = new List<ValidationResult>();
            bool isValidByAnnotations = Validator.TryValidateObject(request, context, validationResults, true);

            // Validar y devolver solo booleanos en requisitos
            string passwordValue;
            if (request.Password == null)
            {
                passwordValue = string.Empty;
            }
            else
            {
                passwordValue = request.Password;
            }

            bool longitudOk = passwordValue.Length >= 8;
            bool tieneMayus = passwordValue.Any(char.IsUpper);
            bool tieneMinus = passwordValue.Any(char.IsLower);
            bool tieneNum = passwordValue.Any(char.IsDigit);
            bool tieneEsp = passwordValue.IndexOfAny(new char[] { '@', '#', '$', '%', '&', '*' }) >= 0;

            var requisitos = new proyectoexamen.SeguridadEntity.SimpleRequisitos
            {
                LongitudMinima = longitudOk,
                TieneMayuscula = tieneMayus,
                TieneMinuscula = tieneMinus,
                TieneNumero = tieneNum,
                TieneEspecial = tieneEsp
            };

            bool esValida = longitudOk && tieneMayus && tieneMinus && tieneNum && tieneEsp;

            request.EsValida = esValida;
            request.Requisitos = requisitos;

            return Ok(request);
        }
    }
}