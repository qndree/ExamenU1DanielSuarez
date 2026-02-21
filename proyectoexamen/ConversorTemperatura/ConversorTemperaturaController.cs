using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace proyectoexamen.ConversorTemperatura
{
    [Route("api/conversiones")]
    [ApiController]
    public class ConversorTemperaturaController : ControllerBase
    {
        // La ruta a introducir es: GET /api/conversiones/temperatura?valor={valor}&de={escalaOrigen}&a={escalaDestino}
        
        [HttpGet("temperatura")]
        public IActionResult ConvertirTemperatura(double valor, string de, string a)
        {
            if (de == null || a == null || (!de.Equals("C", StringComparison.OrdinalIgnoreCase) && !de.Equals("F", StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest(new { Message = "La unidad de origen debe ser 'C' para Celsius o 'F' para Fahrenheit." });
            }

            double resultado;
            string unidadDestino;

            if (de.Equals("C", StringComparison.OrdinalIgnoreCase))
            {
                resultado = Math.Round((valor * 9 / 5) + 32, 2);
                unidadDestino = "Farenheit";
            }
            else
            {
                resultado = Math.Round((valor - 32) * 5 / 9, 2);
                unidadDestino = "Celsius";
            }

            var respuesta = new
            {
                GradosOriginales = valor,
                UnidadOriginal = de.ToUpper(),
                GradosConvertidos = resultado,
                UnidadConvertida = unidadDestino
            };

            return Ok(respuesta);
        }
    }
}