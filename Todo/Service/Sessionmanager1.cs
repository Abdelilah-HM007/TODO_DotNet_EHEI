using System.Text.Json;
using Todo.Models;

namespace Todo.Service
{
    public class Sessionmanager1:ISessionmanager1
    {
        public void Add(String key,Object obj,HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);

        }
        public T Get<T>(String key, HttpContext context)
        {

            if (context.Session.GetString(key) == null) return default;
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key));
        }
    }
}
