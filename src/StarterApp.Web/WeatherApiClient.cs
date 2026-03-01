using StarterApp.Web.Models;

namespace StarterApp.Web;

internal sealed class WeatherApiClient
{
    private readonly HttpClient _httpClient;

    // Use a standard constructor
    public WeatherApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherForecast[]> GetWeatherAsync(int maxItems = 10, CancellationToken cancellationToken = default)
    {
        List<WeatherForecast>? forecasts = null;

        // Use the Source Generation context created above
        var options = WeatherSerializationContext.Default.WeatherForecast;

        await foreach (var forecast in _httpClient
            .GetFromJsonAsAsyncEnumerable("/weatherforecast", options, cancellationToken)
            .ConfigureAwait(false))
        {
            if (forecasts?.Count >= maxItems) break;
            if (forecast is not null)
            {
                forecasts ??= [];
                forecasts.Add(forecast);
            }
        }

        return forecasts?.ToArray() ?? [];
    }
}
