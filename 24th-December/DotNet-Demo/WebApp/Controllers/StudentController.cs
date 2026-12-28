using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

public class StudentController : Controller
{
    public IActionResult Index()
    {
        Student stu = new Student
        {
            Id = 101,
            Name = "Rahul",
            Course = "C#",
            Marks = 85
        };
        return View(stu);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student stu)
    {
        if(ModelState.IsValid) //onlyallows access to Details if all requirmenrs are met
        {
            return View("Details", stu);
        }

        return View(stu);
    }
}
