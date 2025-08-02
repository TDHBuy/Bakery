using System.Web.Http;
using System.Net.Http.Headers;

namespace HPCakes
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Cấu hình routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/v1/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Cấu hình để trả về JSON mặc định
            config.Formatters.JsonFormatter.SupportedMediaTypes
                .Add(new MediaTypeHeaderValue("text/html"));

            // Cấu hình JSON serializer
            var jsonSettings = config.Formatters.JsonFormatter.SerializerSettings;
            jsonSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
            jsonSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();

            // Bỏ comment nếu bạn muốn chỉ sử dụng JSON
            // config.Formatters.Remove(config.Formatters.XmlFormatter);

            // Cấu hình CORS nếu cần
            // EnableCorsAttribute cors = new EnableCorsAttribute("*", "*", "*");
            // config.EnableCors(cors);
        }
    }
}
