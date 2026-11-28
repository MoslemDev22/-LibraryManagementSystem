
using LibraryManagementSystem.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class CategoriesController : Controller
    {
        private ApplicationDbContext db =
            new ApplicationDbContext();

        // GET: Categories
        // دسترسی برای همه کاربران
        [AllowAnonymous]
        public ActionResult Index()
        {
            var categories = db.Categories
                .OrderBy(c => c.Name)
                .ToList();

            return View(categories);
        }

        // GET: Categories/Details/5
        // دسترسی برای همه کاربران
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Details(int id)
        {
            var category = db.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // GET: Categories/Edit/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var category = db.Categories.Find(id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // POST: Categories/Edit/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State =
                    EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // GET: Categories/Delete/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var category = db.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var category = db.Categories
                .Include(c => c.Books)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            if (category.Books.Any())
            {
                TempData["ErrorMessage"] =
                    "Cannot delete this category because books are assigned to it.";

                return RedirectToAction("Index");
            }

            db.Categories.Remove(category);
            db.SaveChanges();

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
