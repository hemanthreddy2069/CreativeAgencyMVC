using System.Web.Mvc;

namespace CreativeAgency.Web.Controllers
{
    public class BlogController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Detail(string slug)
        {
            ViewBag.Slug = slug;
            return View();
        }
    }
}