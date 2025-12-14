namespace Todo.Service
{
    public class CookieService : ICookieService
    {
        public string Get(string key, HttpContext context)
        {
            return context.Request.Cookies[key];
        }

        public void Remove(string key, HttpContext context)
        {
           context.Response.Cookies.Delete(key);
        }

        public void Set(string key, string value, int? expireTime, HttpContext context)
        {
            CookieOptions option = new CookieOptions();
            if (expireTime.HasValue)
                option.Expires = DateTime.Now.AddDays(expireTime.Value);
            else
                option.Expires = DateTime.Now.AddMilliseconds(10);
            
            context.Response.Cookies.Append(key, value, option);
        }
    }
}
