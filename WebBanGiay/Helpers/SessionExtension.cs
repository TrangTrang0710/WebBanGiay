using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace WebBanGiay.Helpers
{
    public static class SessionExtensions
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            AllowTrailingCommas = true
        };

        // Lưu object vào Session (dưới dạng JSON)
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            var json = JsonSerializer.Serialize(value, _options);
            session.SetString(key, json);
        }

        // Lấy object từ Session (deserialize JSON)
        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var jsonData = session.GetString(key);

            if (string.IsNullOrEmpty(jsonData))
                return default!;

            return JsonSerializer.Deserialize<T>(jsonData, _options)!;
        }
    }
}
