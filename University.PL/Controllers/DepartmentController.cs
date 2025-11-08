using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.BLL.Interfaces;
using University.DAL.Data;
using University.DAL.Entities;
using University.Models.ViewModels;
using University.PL.Models.Repositories;

namespace DemoMVC.Controllers
{
    public class DepartmentController : Controller
    {
        //to connect with Database in the controller you need to create object from dbcontext clas  
        IEntityRepository<Department> departmentRepo;
        DepartmentCourseRepository departmentCourseRepo;
        UniversityDbContext dbContext;
        IDepartmentRepository departmentStudRepo;
        ICourseRepository courseRepo;
        IStudentCourseRepository studcrsRepo;
        public DepartmentController(IEntityRepository<Department> _departmentRepo 
            , DepartmentCourseRepository _departmentCourseRepo 
            , UniversityDbContext _dbContext , IDepartmentRepository _departmentStudRepo
            , ICourseRepository _courseRepo , IStudentCourseRepository _studcrsRepo)
        {
            departmentRepo = _departmentRepo;
            departmentCourseRepo = _departmentCourseRepo;
            dbContext = _dbContext;
            departmentStudRepo = _departmentStudRepo;
            courseRepo = _courseRepo;
            studcrsRepo = _studcrsRepo;
        }
        //index Action method to list data of model
        public IActionResult Index()
        {
           var model = departmentRepo.GetAll();
            return View(model);
        }
        [HttpGet]
        [Authorize(Roles ="Admin")]
        public IActionResult Create()
        {
            return View();
        }
        //// recieve data from request and save it to database
        [HttpPost]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Department dept)
        {
            //dbContext.Departments.Add(dept);
            //dbContext.SaveChanges();
            //return Redirect("index");
            departmentRepo.Insert(dept);
            departmentRepo.Save();
            return RedirectToAction("index");
        }

        public IActionResult Details(int id)
        {
            
            //var model = dbContext.Departments.Find(id);
            //return View(model);
            var model = departmentRepo.GetById(id);
            return View(model);

        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var model = departmentRepo.GetById(id.Value);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        [HttpPost]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Department dept)
        {
            //dbContext.Departments.Update(dept);
            //dbContext.SaveChanges();
            //return RedirectToAction("index");
            departmentRepo.Update(dept);
            departmentRepo.Save();
            return RedirectToAction("index");

        }

        //public IActionResult Delete(Department dept)
        //{
        //    dbContext.Departments.Remove(dept);
        //    dbContext.SaveChanges();
        //    return RedirectToAction("index");
        //}

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var model = departmentRepo.GetById(id.Value);
           if(model == null)
            {
                return NotFound();
            }
            if (model.Students != null && model.Students.Any())
            {
                return RedirectToAction(nameof(Index));
            }
            
                departmentRepo.Delete(id.Value);
                departmentRepo.Save();
                return RedirectToAction("index");
        }
        [HttpGet]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult EditCourses (int id)
        {
            var model= departmentCourseRepo.GetDepartmentCourse(id);
            return View(model);
        }

        [HttpPost]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult EditCourses (DepartmentCourseUpdateVM model)
        {
            departmentCourseRepo.UpdateDepartmentCourse(model);
            departmentCourseRepo.Save();
            return RedirectToAction("index");
        }

        public IActionResult ViewCourses(int id)
        {
            var model = departmentCourseRepo.GetDepartmentWithCourses(id);
            return View(model);
        }
        [HttpGet]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateStudentDegree(int deptid, int crsid)
        {
            var dept = departmentStudRepo.GetDepartmentWithStudents(deptid);
            if (dept == null) return NotFound();

            var crs = courseRepo.GetCourseById(crsid);
            if (crs == null) 
                return NotFound();

            var studentDegrees = dept.Students.Select(student =>
            {
                var existingGrade = dbContext.StudentCourses
                    .FirstOrDefault(sc => sc.StudentId == student.Id && sc.CourseId == crsid);

                return new StudentDegreeVM
                {
                    StudentId = student.Id,
                    StudentName = student.Name,
                    Grade = existingGrade?.Grade
                };
            }).ToList();

            var viewModel = new UpdateStudentDegreeVM
            {
                Department = dept,
                Course = crs,
                StudentsDegrees = studentDegrees
            };

            return View(viewModel);
        }
        [HttpPost]
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateStudentDegree(UpdateStudentDegreeVM model)
        {
            if (model.StudentsDegrees.Any(s => s.Grade < 0 || s.Grade > 100))
            {
                Console.WriteLine("ErrorOccured");
                //ModelState.AddModelError("", "All grades must be between 0 and 100.");
                //return View(model);
            }

            foreach (var item in model.StudentsDegrees)
            {
                if (item.Grade.HasValue)
                {
                    studcrsRepo.AddStudentGrade(model.Course.Id, item.StudentId, item.Grade.Value);
                }
            }

            studcrsRepo.Save();
            TempData["SuccessMessage"] = "Grades updated successfully!";
            return RedirectToAction("Index");
        }

        }
}
