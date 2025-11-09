using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace _24DH112651_Be2
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        protected void Application_PostAuthenticateRequest(Object sender, EventArgs e)
        {
            var authCookie = HttpContext.Current.Request.Cookies[FormsAuthentication.FormsCookieName];
            if (authCookie != null)
            {
                try
                {
                    var authTicket = FormsAuthentication.Decrypt(authCookie.Value);
                    if (authTicket != null && !authTicket.Expired)
                    {
                        // Lấy Role (vd: "Customer" hoặc "Admin") từ UserData
                        string[] roles = authTicket.UserData.Split(',');

                        // Tạo một "danh tính" mới chứa Role
                        var newUser = new GenericPrincipal(new GenericIdentity(authTicket.Name), roles);

                        // Gán danh tính đó cho người dùng hiện tại
                        HttpContext.Current.User = newUser;
                    }
                }
                catch
                {
                    // Bỏ qua nếu cookie bị lỗi
                }
            }
        }
        }
}
