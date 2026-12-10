using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentStore _store;

        public StudentController(IStudentStore store)
            => _store = store;

        public IActionResult Index()
            => View(_store.GetAll());

        public IActionResult  Details(int id)
        {
            var student = _store.Find(id);
            if (student is null) return NotFound();
            return View(student);
        }
         
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(StudentModel model)
        {
            if (ModelState.IsValid)
            {
                _store.Add(model);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
    }

}