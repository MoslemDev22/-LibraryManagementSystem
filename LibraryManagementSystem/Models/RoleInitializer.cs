
using System;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace LibraryManagementSystem.Models
{
    public class RoleInitializer
    {
        public static void Initialize()
        {
            using (var context = new ApplicationIdentityDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(
                    new RoleStore<IdentityRole>(context)
                );

                string[] roles =
                {
                    "SuperAdmin",
                    "Admin",
                    "User"
                };

                // Create roles if they do not exist
                foreach (var roleName in roles)
                {
                    if (!roleManager.RoleExists(roleName))
                    {
                        var result = roleManager.Create(
                            new IdentityRole(roleName)
                        );

                        if (!result.Succeeded)
                        {
                            throw new Exception(
                                string.Join(", ", result.Errors)
                            );
                        }
                    }
                }

                var userManager = new UserManager<ApplicationUser>(
                    new UserStore<ApplicationUser>(context)
                );

                // Find Super Admin account
                var superAdmin = userManager.FindByName("MoslemDev22");

                if (superAdmin == null)
                {
                    throw new Exception(
                        "Super Admin account MoslemDev22 was not found."
                    );
                }

                // Find Admin account
                var admin = userManager.FindByName("MoslemDev23");

                if (admin == null)
                {
                    throw new Exception(
                        "Admin account MoslemDev23 was not found."
                    );
                }

                // Assign SuperAdmin role
                if (userManager.IsInRole(superAdmin.Id, "Admin"))
                {
                    userManager.RemoveFromRole(
                        superAdmin.Id, "Admin"
                    );
                }

                if (!userManager.IsInRole(superAdmin.Id, "SuperAdmin"))
                {
                    var result = userManager.AddToRole(
                        superAdmin.Id, "SuperAdmin"
                    );

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            string.Join(", ", result.Errors)
                        );
                    }
                }

                // Assign Admin role
                if (userManager.IsInRole(admin.Id, "SuperAdmin"))
                {
                    userManager.RemoveFromRole(
                        admin.Id, "SuperAdmin"
                    );
                }

                if (!userManager.IsInRole(admin.Id, "Admin"))
                {
                    var result = userManager.AddToRole(
                        admin.Id, "Admin"
                    );

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            string.Join(", ", result.Errors)
                        );
                    }
                }
            }
        }
    }
}
