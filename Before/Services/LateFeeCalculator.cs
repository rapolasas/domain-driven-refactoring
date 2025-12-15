using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Before.Models;

namespace Before.Services;

public interface ILateFeeCalculator
{
    Task<int> CalculateLateFee(Member member, BookCategory bookCategory, CancellationToken cancellationToken);
}

public class LateFeeCalculator : ILateFeeCalculator
{
    private readonly HttpClient _httpClient;

    public LateFeeCalculator(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int> CalculateLateFee(Member member, BookCategory bookCategory, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(
            $"/calculate-late-fee?email={member.Email}&bookCategory={bookCategory.Name}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var lateFee = await JsonSerializer.DeserializeAsync<int>(responseStream, cancellationToken: cancellationToken);
        return lateFee;
    }
}