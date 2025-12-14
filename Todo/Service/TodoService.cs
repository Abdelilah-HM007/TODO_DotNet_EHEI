using System;
using System.Collections.Generic;
using System.Linq;
using Todo.Models;

namespace Todo.Service
{
    public class TodoService : ITodoService
    {
        private readonly ISessionmanager1 _sessionManager;
        private const string SessionKey = "TodosList";

        public TodoService(ISessionmanager1 sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public List<Todos> GetAll(HttpContext context)
        {
            var todos = _sessionManager.Get<List<Todos>>(SessionKey, context);
            return todos ?? new List<Todos>();
        }

        public Todos GetById(Guid id, HttpContext context)
        {
            var todos = GetAll(context);
            return todos.FirstOrDefault(t => t.Id == id);
        }

        public void Add(Todos todo, HttpContext context)
        {
            var todos = GetAll(context);
            todos.Add(todo);
            _sessionManager.Add(SessionKey, todos, context);
        }

        public void Update(Todos todo, HttpContext context)
        {
            var todos = GetAll(context);
            var index = todos.FindIndex(t => t.Id == todo.Id);
            if (index != -1)
            {
                todos[index] = todo;
                _sessionManager.Add(SessionKey, todos, context);
            }
        }

        public void Delete(Guid id, HttpContext context)
        {
            var todos = GetAll(context);
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo != null)
            {
                todos.Remove(todo);
                _sessionManager.Add(SessionKey, todos, context);
            }
        }
    }
}
