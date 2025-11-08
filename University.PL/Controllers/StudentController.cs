using DemoMVC.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University.BLL.Interfaces;
using University.DAL.Entities;
using University.Models.ViewModels;
using University.Repository;

namespace DemoMVC.Controllers
{
    public class StudentController : Controller
    {
        IEntityRepository<Department> departmentRepo;
        IEntityRepository<Student> studentRepo;
        IStudentEmailExist studentEmailExist;
        public StudentController(IEntityRepository<Department> _departmentRepo , IEntityRepository<Student> _studentRepo, IStudentEmailExist _studentEmailExist)
        {
            departmentRepo = _departmentRepo;
            studentRepo = _studentRepo;
            studentEmailExist = _studentEmailExist;
        }
        public IActionResult Index()
        {
            var model = studentRepo.GetAll();
            return View(model);
        }
        [HttpGet]

        public IActionResult Create()
        {
           
            var depts = departmentRepo.GetAll().ToList();
            CreateStudentVM model = new CreateStudentVM() { Student=new Student()};
            model.Departments = depts;
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(CreateStudentVM stud)
        {
            if (ModelState.IsValid)
            {
                studentRepo.Insert(stud.Student);
                studentRepo.Save();
                return RedirectToAction("index");
            }
            else
            {
                //stud.Departments = DepartmentRepo.GetAll().ToList();

                //return View(stud);
                //foreach (var state in ModelState)
                //{
                //    foreach (var error in state.Value.Errors)
                //    {
                //        Console.WriteLine($"Field: {state.Key}, Error: {error.ErrorMessage}");
                //    }
                //}

                stud.Departments = departmentRepo.GetAll().ToList();
                return View(stud);
            }
        }

        [HttpGet]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var stud = studentRepo.GetById(id.Value);
            if (stud == null)
            {
                return NotFound();
            }
            var depts = departmentRepo.GetAll().ToList();
            CreateStudentVM model = new CreateStudentVM() { Student = stud};
            model.Departments = depts;
            return View(model);

        }
        [HttpPost]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(CreateStudentVM stud)
        {
            //dbContext.Students.Update(stud);
            //dbContext.SaveChanges();
            studentRepo.Update(stud.Student);
            studentRepo.Save();
            return RedirectToAction("index");
        }
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (id == null) 
            {
                return BadRequest();
            }
            var model = studentRepo.GetById(id.Value);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var model = studentRepo.GetById(id.Value);
            if (model == null)
            {
                return NotFound();
            }
            studentRepo.Delete(id.Value);
            studentRepo.Save();
            return RedirectToAction("index");
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult CheckEmailExistance()
        {
            string email = (Request.Query["Email"].ToString());
            bool exists = studentEmailExist.EmailExists(email);
            if (exists == true)
            {
                return Json(data: $"Email {email} is already in use");
            }
            else
            {
                return Json(true);
            }
        }
    }
}
