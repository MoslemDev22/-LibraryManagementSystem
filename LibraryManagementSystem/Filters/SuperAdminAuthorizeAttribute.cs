
using System.Web.Mvc;
using System.Web.Routing;

namespace LibraryManagementSystem.Filters
{
    public class SuperAdminAuthorizeAttribute : AuthorizeAttribute
    {
        public SuperAdminAuthorizeAttribute()
        {
            Roles = "SuperAdmin";
        }

        protected override void HandleUnauthorizedRequest(
            AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Request.IsAuthenticated)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                        new
                        {
                            controller = "Account",
                            action = "AccessDenied"
                        }
                    )
                );

                return;
            }

            base.HandleUnauthorizedRequest(filterContext);
        }
    }
}
