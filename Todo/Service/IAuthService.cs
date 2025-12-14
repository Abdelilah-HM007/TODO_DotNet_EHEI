namespace Todo.Service
{
    public interface IAuthService
    {
        bool Login(string username, string password, HttpContext context);
        void Logout(HttpContext context);
        bool IsAuthenticated(HttpContext context);
        // User GetCurrentUser(HttpContext context); // Optional for now
    }
}
