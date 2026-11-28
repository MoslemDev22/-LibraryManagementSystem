
using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class DashboardController : Controller
    {
        private ApplicationDbContext db =
            new ApplicationDbContext();

        private ApplicationIdentityDbContext identityDb =
            new ApplicationIdentityDbContext();

        public ActionResult Index()
        {
            // Total Books
            ViewBag.TotalBooks = db.Books.Count();

            // Total Categories
            ViewBag.TotalCategories = db.Categories.Count();

            // Total Registered Users
            var userManager = new UserManager<ApplicationUser>(
                new UserStore<ApplicationUser>(identityDb)
            );

            ViewBag.TotalUsers = userManager.Users.Count();

            // Available Books
            ViewBag.AvailableBooks =
                db.Books.Count(b => b.IsAvailable);

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
                identityDb.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
