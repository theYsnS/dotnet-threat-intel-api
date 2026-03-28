using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Threat Intelligence API",
        Version = "v1",
        Description = "RESTful API for threat intelligence and IoC management"
    });
});

builder.Services.AddDbContext<ThreatDbContext>(options =>
    options.UseSqlite("Data Source=threat_intel.db"));
builder.Services.AddScoped<IIoCService, IoCService>();
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ThreatDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
