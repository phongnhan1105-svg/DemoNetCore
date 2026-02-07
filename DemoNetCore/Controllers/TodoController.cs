using Microsoft.AspNetCore.Mvc;
using DemoNetCoreMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace DemoNetCoreMVC.Controllers
{
    public class TodoController : Controller
    {
        // Fake DB
        private static List<Todo> todos = new List<Todo>()
        {
            new Todo { Id = 1, Name = "Đi chợ", IsDone = true },
            new Todo { Id = 2, Name = "Chơi thể thao", IsDone = false },
            new Todo { Id = 3, Name = "Chơi game", IsDone = false },
            new Todo { Id = 4, Name = "Học bài", IsDone = true }
        };

        // GET: /Todo
        public IActionResult Index()
        {
            return View(todos);
        }

        // GET: /Todo/Details/1
        public IActionResult Details(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            if (todo == null) return NotFound();
            return View(todo);
        }

        // GET: /Todo/Create

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Todo todo)
        {
            if (ModelState.IsValid)
            {
                todos.Add(todo);
                return RedirectToAction("Index");
            }
            return View(todo);
        }

        // POST: /Todo/Create
        [HttpPost]     

        // GET: /Todo/Edit/1
        public IActionResult Edit(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            if (todo == null) return NotFound();
            return View(todo);
        }

        // POST: /Todo/Edit
        [HttpPost]
        public IActionResult Edit(Todo todo)
        {
            if (ModelState.IsValid)
            {
                var old = todos.FirstOrDefault(x => x.Id == todo.Id);
                if (old == null) return NotFound();

                old.Name = todo.Name;
                old.IsDone = todo.IsDone;

                return RedirectToAction("Index");
            }
            return View(todo);
        }

        // GET: /Todo/Delete/1
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(x => x.Id == id);
            if (todo == null) return NotFound();

            todos.Remove(todo);
            return RedirectToAction("Index");
        }
    }
}
