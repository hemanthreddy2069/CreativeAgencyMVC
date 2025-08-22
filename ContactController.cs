using CreativeAgency.Web.Models;
using System;
using System.Web.Mvc;

namespace CreativeAgency.Web.Controllers
{
    public class ContactController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ContactFormModel model)
        {
            if (ModelState.IsValid)
            {
                model.SubmissionDate = DateTime.Now;
                db.Contacts.Add(model);
                db.SaveChanges();
                return RedirectToAction("Success");
            }
            return View(model);
        }

        public ActionResult Success()
        {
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