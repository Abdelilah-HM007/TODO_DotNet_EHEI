using System;
using System.Collections.Generic;
using Todo.Models;

namespace Todo.Service
{
    public interface ITodoService
    {
        List<Todos> GetAll(HttpContext context);
        Todos GetById(Guid id, HttpContext context);
        void Add(Todos todo, HttpContext context);
        void Update(Todos todo, HttpContext context);
        void Delete(Guid id, HttpContext context);
    }
}
