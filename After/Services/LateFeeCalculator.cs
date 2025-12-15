using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using After.Models;

namespace After.Services
{
    public class LateFeeCalculator : ILateFeeCalculator
    {
        private readonly HttpClient _httpClient;

        public LateFeeCalculator(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> Calculate(Member member, BookCategory bookCategory)
        {
            var response =
                await _httpClient.GetAsync($"/calculate-late-fee?email={member.Email}&bookCategory={bookCategory.Name}");

            response.EnsureSuccessStatusCode();

            await using var responseStream = await response.Content.ReadAsStreamAsync();

            return await JsonSerializer.DeserializeAsync<int>(responseStream);
        }
    }
}

