using Microsoft.AspNetCore.Mvc;
using Todo.Filters;
using Todo.Models;
using Todo.Service;

namespace Todo.Controllers
{
    [TypeFilter(typeof(AuthFilter))]
    public class TodoController : Controller
    {
        private readonly ITodoService _todoService;
        private readonly ICookieService _cookieService;

        public TodoController(ITodoService todoService, ICookieService cookieService)
        {
            _todoService = todoService;
            _cookieService = cookieService;
        }

        public IActionResult Index()
        {
            ViewBag.LastLogout = _cookieService.Get("LastLogout", HttpContext);
            var todos = _todoService.GetAll(HttpContext);
            return View(todos);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Todo.ViewModels.Todoaddvm vm)
        {
            if (ModelState.IsValid)
            {
                var todo = new Todos
                {
                    Libelle = vm.Libelle,
                    Description = vm.Description,
                    Date = vm.Date,
                    Statut = vm.statut
                };
                _todoService.Add(todo, HttpContext);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        public IActionResult Edit(Guid id)
        {
            var todo = _todoService.GetById(id, HttpContext);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        [HttpPost]
        public IActionResult Edit(Todos todo)
        {
            if (ModelState.IsValid)
            {
                _todoService.Update(todo, HttpContext);
                return RedirectToAction(nameof(Index));
            }
            return View(todo);
        }

        public IActionResult Delete(Guid id)
        {
            _todoService.Delete(id, HttpContext);
            return RedirectToAction(nameof(Index));
        }
    }
}
