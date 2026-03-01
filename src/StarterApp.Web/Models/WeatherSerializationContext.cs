using System.Text.Json.Serialization;

namespace StarterApp.Web.Models;

// Add this: The Source Generator creates the 'new' calls for the analyzer to see
[JsonSerializable(typeof(WeatherForecast[]))]
internal sealed partial class WeatherSerializationContext : JsonSerializerContext
{
}
