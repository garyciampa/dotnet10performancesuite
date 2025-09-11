using System.Text.Json;

namespace PerfSamples
{
    /// <summary>
    /// JSON serialization samples using System.Text.Json.
    /// </summary>
    public static class JsonSamples
    {
        private static readonly JsonSerializerOptions _default = new JsonSerializerOptions();

        private static readonly JsonSerializerOptions _opt = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        public static string SerializeDefault<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, _default);
        }

        public static string SerializeOptimized<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, _opt);
        }
    }
}
