using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace CORE.Session.Services
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int AuthenticatedUserId => Convert.ToInt32(_httpContextAccessor.HttpContext.User.Claims.SingleOrDefault(claim => claim.Type == "Id").Value);

        public T Get<T>(string key)
           where T : class // T can be any reference type.
        {
            var value = _httpContextAccessor.HttpContext
                .Session.GetString(key);
            // Retrieves the JSON string value from session by key.
            if (string.IsNullOrEmpty(value))
                return null;
            return JsonSerializer.Deserialize<T>(value);
            // Converts JSON string to object of type T and returns it.
        }

        public void Set<T>(string key, T instance)
            where T : class // T can be any reference type.
        {
            if (instance is not null)
            {
                var value = JsonSerializer.Serialize(instance);
                // Converts object of type T to JSON string.
                _httpContextAccessor.HttpContext.Session.SetString(key, value);
                // Stores the JSON string value in session under
                // the specified key.
            }
        }

        public void Remove(string key)
        {
            _httpContextAccessor.HttpContext.Session.Remove(key);
            // Removes the session value associated with the specified key.
        }
    }
}
