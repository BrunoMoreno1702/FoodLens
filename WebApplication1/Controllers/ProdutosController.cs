using FoodLensAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodLensAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IOpenFoodFactsService _service;

        public ProdutosController(IOpenFoodFactsService service)
        {
            _service = service;
        }

        [HttpGet("{codigoDeBarras}")]
        public async Task<IActionResult> GetProduto(string codigoDeBarras)
        {
            var produto = await _service.ObterProdutoPorCodigoDeBarrasAsync(codigoDeBarras);
            if (produto == null)
                return NotFound(new { message = "Produto não encontrado." });
            return Ok(produto);
        }
    }
}
