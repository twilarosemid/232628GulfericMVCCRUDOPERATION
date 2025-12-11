using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using _232628GulfericMVCCRUDOPERATION.Models;

namespace _232628GulfericMVCCRUDOPERATION.Controllers
{
    // The class name should match the file name (e.g., _232628GulfericCOURSEController.cs)
    public class _232628GulfericCOURSEController : Controller
    {
        // Assuming your DbContext is named _232628GulfericDBContext
        private _232628GulfericDBContext db = new _232628GulfericDBContext();

        // Check if user is logged in (Authentication logic)
        private bool IsAuthenticated()
        {
            return Session["UserID"] != null;
        }

        // GET: Course List (Read)
        public ActionResult Index()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            var courses = db.Courses.ToList();
            return View(courses);
        }

        // GET: Course/Create
        public ActionResult Create()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            return View();
        }

        // POST: Course/Create (Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(_232628GulfericCOURSEMODEL course)
        {
            if (ModelState.IsValid)
            {
                db.Courses.Add(course);
                db.SaveChanges();
                TempData["Success"] = $"Course '{course.COURSECODE}' added successfully!";
                return RedirectToAction("Index");
            }

            return View(course);
        }

        // GET: Course/Edit/5 (Read)
        public ActionResult Edit(int? id)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var course = db.Courses.Find(id);
            if (course == null)
                return HttpNotFound();

            return View(course);
        }

        // POST: Course/Edit/5 (Update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(_232628GulfericCOURSEMODEL course)
        {
            if (ModelState.IsValid)
            {
                db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = $"Course '{course.COURSECODE}' updated successfully!";
                return RedirectToAction("Index");
            }

            return View(course);
        }

        // GET: Course/Delete/5 (Read)
        public ActionResult Delete(int? id)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var course = db.Courses.Find(id);
            if (course == null)
                return HttpNotFound();

            return View(course);
        }

        // POST: Course/Delete/5 (Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var course = db.Courses.Find(id);

            // -------------------------------------------------------------------
            // FIX: Implement check for dependent Student records before deletion.
            // This prevents a Foreign Key violation exception.
            // -------------------------------------------------------------------
            if (db.Students.Any(s => s.COURSEID == id))
            {
                TempData["Error"] = "Cannot delete course: Students are currently enrolled in this course.";
                return RedirectToAction("Index");
            }

            db.Courses.Remove(course);
            db.SaveChanges();
            TempData["Success"] = "Course deleted successfully!";
            return RedirectToAction("Index");
        }

        // Clean up DbContext connection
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