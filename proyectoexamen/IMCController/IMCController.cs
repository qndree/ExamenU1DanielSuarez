using System;
using Microsoft.AspNetCore.Mvc;

namespace proyectoexamen.IMCController
{
    [Route("api/salud")]
    [ApiController]
    public class IMCController : ControllerBase
    {
        // La ruta a introducir en bruno es : GET /api/salud/imc?peso={peso}&altura={altura}
        [HttpGet("imc")]
        public IActionResult CalcularImc(double peso, double altura)
        {
            if (peso <= 0 || altura <= 0)
                return BadRequest(new { Message = "Los valores de peso y altura deben ser mayores que cero." });

            double imc = Math.Round(peso / (altura * altura), 2);

            string clasificacion;
            if (imc < 18.5)
                clasificacion = "Bajo peso";
            else if (imc < 25)
                clasificacion = "Normal";
            else if (imc < 30)
                clasificacion = "Sobrepeso";
            else
                clasificacion = "Obesidad";

            var resultado = new
            {
                Peso = peso,
                Altura = altura,
                Imc = imc,
                Clasificacion = clasificacion
            };

            return Ok(resultado);
        }
    }
}