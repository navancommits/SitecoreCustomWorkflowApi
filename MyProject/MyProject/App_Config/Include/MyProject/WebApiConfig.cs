using System.Web.Http;
using System.Web.Mvc;

namespace MyProject
{
    public static class WebApiConfig
    {
        public static void Register()
        {
            GlobalConfiguration.Configure(config =>
            {
                config.MapHttpAttributeRoutes(); // enables [Route] attributes

                //config.Routes.MapHttpRoute(
                //    name: "ExecuteWorkflow",
                //    routeTemplate: "sitecore/api/ssc/workflow/execute",
                //    defaults: new { controller = "Execute", action = "ExecuteWorkflow" }
                //);
            });
        }
    }
}
