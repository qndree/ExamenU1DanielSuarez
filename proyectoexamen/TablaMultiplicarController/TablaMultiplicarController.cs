using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace proyectoexamen.TablaMultiplcarController
{
    [Route("api/matematicas")]
    [ApiController]
    public class TablaMultiplicarController : ControllerBase
    {
        // GET /api/matematicas/tabla/{numero}?hasta={limite} ==ESTA RUTA ESTA MAL==
        // La ruta a introducir es: GET /api/matematicas/tabla?numero={numero}&hasta={limite}
        [HttpGet("tabla")]
        public IActionResult Tabla(int numero, int hasta = 10)
        {
            if (numero == 0)
                return BadRequest(new { Message = "El parámetro numero debe ser distinto de 0." });

            if (hasta <= 0)
                return BadRequest(new { Message = "El parámetro hasta debe ser mayor que 0." });    

            var tabla = new List<string>();
            for (int i = 1; i <= hasta; i++)
            {
                tabla.Add($"{numero} x {i} = {numero * i}");
            }

            var resultado = new
            {
                numero = numero,
                hasta = hasta,
                tabla = tabla
            };

            return Ok(resultado);
        }
    }
}