using System;

namespace StarterApp.Web.Models;

// Keep it internal to satisfy CA1515
internal sealed record WeatherForecast(
    DateOnly Date,
    int TemperatureC,
    string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
