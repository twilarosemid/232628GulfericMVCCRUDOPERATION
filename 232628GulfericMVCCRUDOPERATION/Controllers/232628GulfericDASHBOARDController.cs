using System;
using System.Linq;
using System.Web.Mvc;
using _232628GulfericMVCCRUDOPERATION.Models;

namespace _232628GulfericMVCCRUDOPERATION.Controllers
{
    public class _232628GulfericDASHBOARDController : Controller
    {
        private _232628GulfericDBContext db = new _232628GulfericDBContext();

        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "_232628GulfericLOGIN");
            }

            // Dashboard statistics
            ViewBag.TotalStudents = db.Students.Count();
            ViewBag.TotalCourses = db.Courses.Count();
            ViewBag.MaleStudents = db.Students.Count(s => s.GENDER.ToLower() == "male");
            ViewBag.FemaleStudents = db.Students.Count(s => s.GENDER.ToLower() == "female");

            // Birthday celebrants this month
            var currentMonth = DateTime.Now.Month;
            ViewBag.BirthdayToday = db.Students.Count(s =>
                s.BDAY.Month == currentMonth && s.BDAY.Day == DateTime.Now.Day);

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}