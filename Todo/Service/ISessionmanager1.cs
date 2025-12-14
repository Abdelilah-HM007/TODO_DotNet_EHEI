namespace Todo.Service
{
    public interface ISessionmanager1
    {
        public void Add(String key, Object obj, HttpContext context);
        public T Get<T>(String key, HttpContext context);
    }
}
