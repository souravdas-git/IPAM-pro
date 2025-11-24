using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace IPAM.Helper
{
    public class StdSessionAuthorizedAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                var sessions = filterContext.HttpContext.Session;
                if (sessions["StdLogedUser"] != null)
                {
                    return;
                }
                else
                {
                    filterContext.Result = new JsonResult
                    {
                        Data = new
                        {
                            status = "401"
                        },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    //xhr status code 401 to redirect
                    filterContext.HttpContext.Response.StatusCode = 401;
                    return;
                }
            }
            var session = filterContext.HttpContext.Session;
            if (session["StdLogedUser"] != null)
            {
                return;
            }
            else
            {
                //Redirect to login page.
                var redirectTarget = new RouteValueDictionary { { "action", "Login" }, { "controller", "Account" } };
                filterContext.Result = new RedirectToRouteResult(redirectTarget);
            }
        }
    }
}