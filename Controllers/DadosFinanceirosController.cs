using ApiDadosFinanceiros.Service;
using Microsoft.AspNetCore.Mvc;

namespace ApiDadosFinanceiros.Controllers
{
    [Route("api/[controller]")]
    public class DadosFinanceirosController : ControllerBase
    {
        private readonly IDadosInterface _dadosInterface;

        public DadosFinanceirosController(IDadosInterface dadosInterface)
        {
            _dadosInterface = dadosInterface;
        }

        [HttpGet]
        public async Task<IActionResult> GetDados()
        {
            var dadosfinanceiros = await _dadosInterface.GetDados();
            return Ok(dadosfinanceiros);
        }
    }
}
