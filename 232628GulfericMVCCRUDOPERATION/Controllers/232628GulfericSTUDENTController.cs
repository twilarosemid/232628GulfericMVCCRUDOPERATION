using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using _232628GulfericMVCCRUDOPERATION.Models;

namespace _232628GulfericMVCCRUDOPERATION.Controllers
{
    public class _232628GulfericSTUDENTController : Controller
    {
        private _232628GulfericDBContext db = new _232628GulfericDBContext();

        // Check if user is logged in
        private bool IsAuthenticated()
        {
            return Session["UserID"] != null;
        }

        // GET: Student List
        public ActionResult Index()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            var students = db.Students.Include(s => s.Course).ToList();
            return View(students);
        }

        // GET: Student/Create
        public ActionResult Create()
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            ViewBag.COURSEID = new SelectList(db.Courses, "COURSEID", "DESCRIPTION");
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(_232628GulfericSTUDENTMODEL student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                TempData["Success"] = "Student added successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.COURSEID = new SelectList(db.Courses, "COURSEID", "DESCRIPTION", student.COURSEID);
            return View(student);
        }

        // GET: Student/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students.Find(id);
            if (student == null)
                return HttpNotFound();

            ViewBag.COURSEID = new SelectList(db.Courses, "COURSEID", "DESCRIPTION", student.COURSEID);
            return View(student);
        }

        // POST: Student/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(_232628GulfericSTUDENTMODEL student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Student updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.COURSEID = new SelectList(db.Courses, "COURSEID", "DESCRIPTION", student.COURSEID);
            return View(student);
        }

        // GET: Student/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!IsAuthenticated())
                return RedirectToAction("Index", "_232628GulfericLOGIN");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.Students.Include(s => s.Course).FirstOrDefault(s => s.STUDENTID == id);
            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction("Index");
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