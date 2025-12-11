using _232628GulfericMVCCRUDOPERATION.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace _232628GulfericMVCCRUDOPERATION.Controllers
{
    public class _232628GulfericREPORTController : Controller
    {
        private _232628GulfericDBContext db = new _232628GulfericDBContext();

        private bool IsAuthenticated()
        {
            return Session["UserID"] != null;
        }

        // All Students Report
        public ActionResult AllStudents()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            var students = db.Students.Include(s => s.Course).OrderBy(s => s.LNAME).ToList();
            return View(students);
        }

        // Students Per Course Report
        // This action now returns data structured as IGrouping, as required by the view.
        // Inside your _232628GulfericREPORTController.cs

        public ActionResult StudentsByCourse()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            // 1. Fetch students and their associated course data (Eager Loading)
            var allStudents = db.Students
                                .Include(s => s.Course)
                                .Where(s => s.Course != null) // Filter out students without a course to prevent errors
                                .ToList();

            // 2. Perform the grouping required by the View's model signature
            // This transforms the List<StudentModel> into the IGrouping type.
            var groupedStudents = allStudents
                .GroupBy(s => s.Course)
                .OrderBy(g => g.Key.DESCRIPTION)
                .ToList();

            // 3. RETURN THE GROUPED DATA
            return View(groupedStudents);
        }

        // Birthday Celebrants Report
        public ActionResult BirthdayCelebrants(int? month)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            var selectedMonth = month ?? DateTime.Now.Month;

            // To prevent potential LINQ-to-Entities errors with BDAY.Month, 
            // we first fetch the list and then filter in memory if needed, 
            // or ensure a calculated property is used in a derived model.
            // Assuming BDAY.Month works for now, but be aware of database provider issues.
            var celebrants = db.Students
                .Where(s => s.BDAY.Month == selectedMonth)
                .Include(s => s.Course)
                .OrderBy(s => s.BDAY.Day)
                .ToList();

            ViewBag.SelectedMonth = selectedMonth;
            ViewBag.MonthName = new DateTime(2000, selectedMonth, 1).ToString("MMMM");
            return View(celebrants);
        }

        // Statistics with Graphs
        public ActionResult Statistics()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            var totalStudents = db.Students.Count();

            // Students per course statistics
            var courseStats = db.Students
                .Where(s => s.Course != null) // Avoid grouping nulls
                .GroupBy(s => s.Course.DESCRIPTION)
                .Select(g => new { Course = g.Key, Count = g.Count() })
                .ToList();

            // Calculate percentages for chart data
            ViewBag.CourseLabels = string.Join(",", courseStats.Select(c => "'" + c.Course + "'"));
            ViewBag.CourseData = string.Join(",", courseStats.Select(c =>
                totalStudents > 0 ? Math.Round((c.Count * 100.0 / totalStudents), 2) : 0));

            // Gender statistics
            var maleCount = db.Students.Count(s => s.GENDER.ToLower() == "male");
            var femaleCount = db.Students.Count(s => s.GENDER.ToLower() == "female");

            ViewBag.MalePercentage = totalStudents > 0 ? Math.Round((maleCount * 100.0 / totalStudents), 2) : 0;
            ViewBag.FemalePercentage = totalStudents > 0 ? Math.Round((femaleCount * 100.0 / totalStudents), 2) : 0;
            ViewBag.TotalStudents = totalStudents;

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