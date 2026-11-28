
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Filters;

namespace LibraryManagementSystem.Controllers
{
    [SuperAdminAuthorize]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController()
        {
            var store = new UserStore<ApplicationUser>(
                new ApplicationIdentityDbContext()
            );

            _userManager = new UserManager<ApplicationUser>(store);
        }

        // GET: Users
        public ActionResult Index()
        {
            var model = new UserManagementViewModel();

            var users = _userManager.Users.ToList();

            foreach (var user in users)
            {
                model.Users.Add(new UserItemViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = _userManager.GetRoles(user.Id)
                });
            }

            return View(model);
        }

        // POST: Users/ChangeRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeRole(string userId, string role)
        {
            // Only Admin and User roles can be assigned
            if (role != "Admin" && role != "User")
            {
                TempData["Error"] = "نقش انتخاب‌شده معتبر نیست.";
                return RedirectToAction("Index");
            }

            var user = _userManager.FindById(userId);

            if (user == null)
            {
                TempData["Error"] = "کاربر موردنظر پیدا نشد.";
                return RedirectToAction("Index");
            }

            // Protect SuperAdmin account
            if (_userManager.IsInRole(userId, "SuperAdmin"))
            {
                TempData["Error"] =
                    "امکان تغییر نقش حساب SuperAdmin وجود ندارد.";

                return RedirectToAction("Index");
            }

            // Remove previous Admin role
            if (_userManager.IsInRole(userId, "Admin"))
            {
                var removeResult = _userManager.RemoveFromRole(
                    userId, "Admin"
                );

                if (!removeResult.Succeeded)
                {
                    TempData["Error"] =
                        "حذف نقش قبلی با خطا مواجه شد.";

                    return RedirectToAction("Index");
                }
            }

            // Remove previous User role
            if (_userManager.IsInRole(userId, "User"))
            {
                var removeResult = _userManager.RemoveFromRole(
                    userId, "User"
                );

                if (!removeResult.Succeeded)
                {
                    TempData["Error"] =
                        "حذف نقش قبلی با خطا مواجه شد.";

                    return RedirectToAction("Index");
                }
            }

            // Assign new role
            var result = _userManager.AddToRole(userId, role);

            if (result.Succeeded)
            {
                TempData["Success"] =
                    "نقش کاربر با موفقیت تغییر کرد.";
            }
            else
            {
                TempData["Error"] =
                    string.Join(" ", result.Errors);
            }

            return RedirectToAction("Index");
        }

        // POST: Users/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string userId)
        {
            // Find user
            var user = _userManager.FindById(userId);

            if (user == null)
            {
                TempData["Error"] = "کاربر موردنظر پیدا نشد.";
                return RedirectToAction("Index");
            }

            // Protect SuperAdmin account
            if (_userManager.IsInRole(userId, "SuperAdmin"))
            {
                TempData["Error"] =
                    "امکان حذف حساب SuperAdmin وجود ندارد.";

                return RedirectToAction("Index");
            }

            // Delete user
            var result = _userManager.Delete(user);

            if (result.Succeeded)
            {
                TempData["Success"] =
                    "کاربر با موفقیت حذف شد.";
            }
            else
            {
                TempData["Error"] =
                    string.Join(" ", result.Errors);
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _userManager.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
