var builder = DistributedApplication.CreateBuilder(args);

var weatherApi = builder.AddProject<Projects.WeatherApi>("weatherapi");

builder.AddProject<Projects.BlazorFrontend>("blazorfrontend")
    .WithReference(weatherApi);

builder.Build().Run();
