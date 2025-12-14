using Todo.Models;

namespace Todo.Service
{
    public class AuthService : IAuthService
    {
        private readonly ISessionmanager1 _sessionManager;

        public AuthService(ISessionmanager1 sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public bool IsAuthenticated(HttpContext context)
        {
            var user = _sessionManager.Get<User>("currentUser", context);
            return user != null;
        }

        public bool Login(string username, string password, HttpContext context)
        {
            // Hardcoded check for demonstration as requested
            if (username == "admin" && password == "admin")
            {
                var user = new User { Username = username };
                _sessionManager.Add("currentUser", user, context);
                return true;
            }
            return false;
        }

        public void Logout(HttpContext context)
        {
            context.Session.Remove("currentUser");
        }
    }
}
