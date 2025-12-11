using Microsoft.AspNetCore.Routing.Constraints;

namespace Emptyproject02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var WebApplicationbuilder = WebApplication.CreateBuilder();
            #region ConfigureServices
            WebApplicationbuilder.Services.AddControllersWithViews();
            #endregion
            var app = WebApplicationbuilder.Build();
            #region Configure
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseStaticFiles();

            app.MapGet("/", async context =>
            {
                await context.Response.WriteAsync("Hello World!");
            });

            //app.MapGet("/Hamada", async context =>
            //{
            //    await context.Response.WriteAsync("Hello Hamada!");
            //});
            //  app.MapGet("/name", async context =>
            // var Name =Context.GetRouteValue("name");
            //await Context.Response.WriteAsync($"Hello {Name}!");  
            //   await Context.Response.WriteAsync($"Hello{Context.Request.RouteValues["name !"]"}
            //  );// X{Segmant}
            //Route for index
            // app.MapGet("/index", () => ("Hello from  Index!"));
            //baseURL /Movies/GetMovie/10
            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "{controller = Movies}/{action = Index}/{Id:?}"
            // // defaults: new { action = "Index" , controller ="Movies"},
            //   // constraints: new { Id = @"\d[2]"}
           
            //    );

            #endregion
            app.Run();

        }
    }
}

       
