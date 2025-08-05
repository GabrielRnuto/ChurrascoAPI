using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChurrascoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChurrascoController : ControllerBase
    {
        [HttpPost]
        public IActionResult Calcular([FromBody] List<ConvidadoDto> convidados)
        {
            int totalHomens = 0;
            int totalMulheres = 0;
            int totalCriancas = 0;

            double totalCarne = 0;
            double totalBebida = 0;

            foreach (var convidado in convidados)
            {
                if (convidado.Idade <= 10)
                {
                    totalCriancas++;
                    totalCarne += 200;
                    totalBebida += 0.6;
                }
                else if (convidado.Sexo == "M")
                {
                    totalHomens++;
                    totalCarne += 400;
                    totalBebida += 1.2;
                }
                else if (convidado.Sexo == "F")
                {
                    totalMulheres++;
                    totalCarne += 300;
                    totalBebida += 1.0;
                }
            }

            var resultado = new
            {
                TotalConvidados = convidados.Count,
                TotalHomens = totalHomens,
                TotalMulheres = totalMulheres,
                TotalCriancas = totalCriancas,
                KilosDeCarne = totalCarne / 1000,
                LitrosDeBebida = totalBebida
            };

            return Ok(resultado);
        }
    }
}
