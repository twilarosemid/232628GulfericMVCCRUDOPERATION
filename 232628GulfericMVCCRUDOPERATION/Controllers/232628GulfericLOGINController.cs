using System.Linq;
using System.Web.Mvc;
using _232628GulfericMVCCRUDOPERATION.Models;

namespace _232628GulfericMVCCRUDOPERATION.Controllers
{
    public class _232628GulfericLOGINController : Controller
    {
        private _232628GulfericDBContext db = new _232628GulfericDBContext();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string fname, string lname, string password)
        {
            if (string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(lname) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "All fields are required";
                return View();
            }

            var user = db.Users.FirstOrDefault(u =>
                u.FNAME == fname &&
                u.LNAME == lname &&
                u.PASSWORD == password);

            if (user != null)
            {
                Session["UserID"] = user.USERID;
                Session["UserName"] = user.FNAME + " " + user.LNAME;
                return RedirectToAction("Index", "_232628GulfericDASHBOARD");
            }

            ViewBag.Error = "Invalid credentials. Please try again.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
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