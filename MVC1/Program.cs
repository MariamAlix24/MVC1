namespace MVC1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create a builder for the web application
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.services.AddControllers();
            //builder.Services.AddMvc();
            //builder.Services.AddMvcCore();

            var app = builder.Build();
            app.UseMiddleware<CustomMiddlewares.RequestTimingMiddleware>();
            app.Use(async (context, next) =>
            {
                Console.WriteLine("Request");//request
                await next.Invoke();//call the next middleware
                Console.WriteLine("Response");//response
            });
            ////middleware pipeline after request is received and before response is sent back to the client
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            //app.MapControllerRoute(
            //    name: "shop",
            //    pattern: "shop/getbyid/{id}",//url https://localhost:7123/shop/getbyid/1
            //    defaults: new { controller = "Product", action = "GetProductById" }
            //    )
            //    .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
