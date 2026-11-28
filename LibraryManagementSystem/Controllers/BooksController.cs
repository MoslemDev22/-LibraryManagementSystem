
using LibraryManagementSystem.Models;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Books
        // دسترسی برای همه کاربران
        [AllowAnonymous]
        public ActionResult Index(string searchString)
        {
            var books = db.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                books = books.Where(b =>
                    b.Title.Contains(searchString) ||
                    b.Author.Contains(searchString) ||
                    (b.Category != null &&
                     b.Category.Name.Contains(searchString))
                );
            }

            ViewBag.SearchString = searchString;

            return View(books.ToList());
        }

        // GET: Books/Details/5
        // دسترسی برای همه کاربران
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Details(int id)
        {
            var book = db.Books
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return HttpNotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                db.Categories,
                "Id",
                "Name"
            );

            return View();
        }

        // POST: Books/Create
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories,
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // GET: Books/Edit/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var book = db.Books.Find(id);

            if (book == null)
            {
                return HttpNotFound();
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories,
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // POST: Books/Edit/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State =
                    System.Data.Entity.EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories,
                "Id",
                "Name",
                book.CategoryId
            );

            return View(book);
        }

        // GET: Books/Delete/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public ActionResult Delete(int id)
        {
            var book = db.Books.Find(id);

            if (book == null)
            {
                return HttpNotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        // فقط Admin
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var book = db.Books.Find(id);

            if (book == null)
            {
                return HttpNotFound();
            }

            db.Books.Remove(book);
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
