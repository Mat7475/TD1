using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using TD1Front.Service.Interface;

namespace TD1Front.Service.Implementation
{
    public class WebServiceGeneric<T> : IWebService<T>
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;

        public WebServiceGeneric(HttpClient httpClient, string endpoint)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:5283/api/");
            _endpoint = endpoint; 
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<T>>($"{_endpoint}/GetAll");
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<T>($"{_endpoint}/GetByID/{id}");
        }

        public async Task<T> CreateAsync(T entity)
        {
            var response = await _httpClient.PostAsJsonAsync($"{_endpoint}/Post", entity);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task UpdateAsync(int id, T entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_endpoint}/Update/{id}", entity);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_endpoint}/Delete/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<IEnumerable<T>> GetWithParamsAsync(Dictionary<string, string?> parameters)
        {
            var queryString = string.Join("&", parameters
                .Where(p => !string.IsNullOrEmpty(p.Value))
                .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value!)}"));

            var url = string.IsNullOrEmpty(queryString) ? $"{_endpoint}/GetProduitFilters/filter" : $"{_endpoint}/GetProduitFilters/filter?{queryString}";

            var response = await _httpClient.GetFromJsonAsync<IEnumerable<T>>(url);
            return response ?? new List<T>();
        }
    }
}
