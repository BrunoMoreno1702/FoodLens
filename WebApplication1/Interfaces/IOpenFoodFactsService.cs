namespace FoodLensAPI.Interfaces
    
{
    using FoodLensAPI.Models;

    public interface IOpenFoodFactsService
    {
        Task<Produto> ObterProdutoPorCodigoDeBarrasAsync(string codigoDeBarras);
    }
}
