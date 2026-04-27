using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVC_Store.Infrastructure.Extensions
{
    public static class SessionExtension
    {
        //public static void SetJson(this ISession session,string key,object value)
        //{
        //    session.SetString(key, JsonSerializer.Serialize(value));
        //}
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = false
        };

        public static void SetJson<T>(this ISession session,string key,T value)
        {
            session.SetString(key,JsonSerializer.Serialize(value,_options));
        }

        public static T? GetJson<T>(this ISession session,string key)
        {
            var data = session.GetString(key);
            return string.IsNullOrEmpty(data) ? default(T) : JsonSerializer.Deserialize<T>(data,_options);
        }


    }
}
