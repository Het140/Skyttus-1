using Microsoft.AspNetCore.Mvc;
using assignment6.Models;
using System.Collections.Generic;

namespace assignment6.Controllers
{
    public class StudentController : Controller
    {
        // In-memory list of students
        private static List<Student> students = new List<Student>();

        // GET: /Student
        public IActionResult Index()
        {
            return View(students);
        }

        // GET: /Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                students.Add(student);
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: /Student/Edit/{id}
        public IActionResult Edit(int id)
        {
            if (id < 0 || id >= students.Count)
                return NotFound();

            return View(students[id]);
        }

        // POST: /Student/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (ModelState.IsValid)
            {
                students[id] = student;
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: /Student/Delete/{id}
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= students.Count)
                return NotFound();

            return View(students[id]);
        }

        // POST: /Student/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (id >= 0 && id < students.Count)
                students.RemoveAt(id);

            return RedirectToAction(nameof(Index));
        }
    }
}


