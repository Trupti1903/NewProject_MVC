using NewProject_MVC.Models;
using System.Web.Mvc;

namespace NewProject_MVC.Controllers
{
    public class StudentController : Controller
    {
        // Database helper object
        STUDENTDB db = new STUDENTDB();

        // GET: Add Student
        [HttpGet]
        public ActionResult Addstudent()
        {
            return View();
        }

        // POST: Add Student
        [HttpPost]
        public ActionResult Addstudent(student s)
        {
            if (ModelState.IsValid)
            {
                db.ADDSTUDENT(s);
                return RedirectToAction("Addstudent");
            }
            return View(s);
        }

        // GET: Edit Student
        [HttpGet]
        public ActionResult EditStudent()
        {
            return View();
        }

        // POST: Edit Student
        [HttpPost]
        public ActionResult EditStudent(student s1)
        {
            if (ModelState.IsValid)
            {
                db.UPDATESTUDENT(s1);
                return RedirectToAction("EditStudent");
            }
            return View(s1);
        }
    }
}
