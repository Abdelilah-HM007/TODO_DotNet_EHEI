namespace Todo.Service
{
    public interface ICookieService
    {
        void Set(string key, string value, int? expireTime, HttpContext context);
        string Get(string key, HttpContext context);
        void Remove(string key, HttpContext context);
    }
}
