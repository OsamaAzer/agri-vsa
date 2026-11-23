using AMS.API;

using Scalar.AspNetCore;

using static AMS.API.Data.AppDbContextInitializer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPresentation();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "AMS API V1");

        options.EnableDeepLinking();
        options.DisplayRequestDuration();
        options.EnableFilter();
    });
    app.MapScalarApiReference();

    await InitialiserExtensions.InitialiseDatabaseAsync(app);
}
else
{
    app.UseHsts();
}
app.UseCoreMiddlewares();

app.UseAntiforgery();

app.MapStaticAssets();

app.Run();
