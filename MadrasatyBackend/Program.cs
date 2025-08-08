using MadrasatyBackend.Infrastructure.Persistence;
using MadrasatyBackend.Infrastructure.Persistence.Seed;
using MadrasatyBackend.Application;
using WebAPI;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Infrastructure.Services;



var builder = WebApplication.CreateBuilder(args);

// ✅ Add services to the container
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebApiServices();
builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();


// Add Swagger services for OpenAPI documentation generation
builder.Services.AddEndpointsApiExplorer(); // Register API Explorer
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MadrasatyBackend API",
        Version = "v1"
    });
});


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
    });

builder.Services.AddScoped<IRBAC, RbacService>();



var app = builder.Build();


// ✅ DB Initialization and Seeding in a clean, logged, safe block
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var initialiser = services.GetRequiredService<ApplicationDbContextInitialiser>();
        //await initialiser.InitialiseAsync();    // Apply migrations automatically
        //await initialiser.SeedAsync();          // Seed initial data
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database initialization.");
        throw; // rethrow to fail fast if migration/seed fails
    }
}

// ✅ HTTP request pipeline configuration
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHealthChecks("/health");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MadrasatyBackend API V1");
    //c.RoutePrefix = "api"; // Swagger UI accessible à https://localhost:5001/api
});



app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Rediriger / vers /swagger
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});


// ✅ Routing configuration
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapRazorPages();
app.MapFallbackToFile("index.html");

await app.RunAsync();
