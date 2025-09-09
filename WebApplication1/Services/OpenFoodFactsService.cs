namespace FoodLensAPI.Services
{
    using FoodLensAPI.Interfaces;
    using FoodLensAPI.Models;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Text.Json;

    public class OpenFoodFactsService : IOpenFoodFactsService
    {
        private readonly HttpClient _httpClient;

        public OpenFoodFactsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Produto> ObterProdutoPorCodigoDeBarrasAsync(string codigoDeBarras) 
        {
            var url = $"https://world.openfoodfacts.org/api/v0/product/{codigoDeBarras}.json";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var product = json.GetProperty("product");

            return new Produto
            {
                Nome = product.GetProperty("product_name").GetString(),
                Marca = product.GetProperty("brands").GetString(),
                Categoria = product.GetProperty("categories").GetString(),
                Nutriscore = product.GetProperty("nutrition_grades").GetString(),
                Ingredientes = product.GetProperty("ingredients_text").GetString()
            };
        }
    }
}
