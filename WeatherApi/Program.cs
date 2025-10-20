
namespace WeatherApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.AddServiceDefaults();

            var app = builder.Build();

            app.MapDefaultEndpoints();

            app.UseHttpsRedirection();

            var summaries = new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };

            app.MapGet("/weatherforecast", async (HttpContext httpContext) =>
                {
                    //var chance = Random.Shared.Next(1, 100);
                    //if (chance <= 50)
                    //{
                    //    //httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                    //    await Task.Delay(500);
                    //    return Results.Problem("Simulated server error.");
                    //}

                    var forecast = Enumerable.Range(1, 5).Select(index =>
                            new WeatherForecast
                            {
                                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                                TemperatureC = Random.Shared.Next(-20, 55),
                                Summary = summaries[Random.Shared.Next(summaries.Length)]
                            })
                        .ToArray();
                    return Results.Ok(forecast);
                });

            app.Run();
        }
    }
}
