
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;
using LibraryManagementSystem.Models;


[assembly: OwinStartup(typeof(LibraryManagementSystem.Startup))]

namespace LibraryManagementSystem
{
    public class Startup
    {

        public void Configuration(IAppBuilder app)
        {
            // Initialize application roles
            RoleInitializer.Initialize();

            app.UseCookieAuthentication(
                new CookieAuthenticationOptions
                {
                    AuthenticationType =
                        DefaultAuthenticationTypes.ApplicationCookie,

                    LoginPath = new PathString("/Account/Login"),

                    ExpireTimeSpan =
                        System.TimeSpan.FromMinutes(30),

                    SlidingExpiration = true
                });
        }
    }
}
