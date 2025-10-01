using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Data;
using ProductManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework DbContext
// This configures Entity Framework to use SQLite with the connection string from appsettings.json
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add CORS (Cross-Origin Resource Sharing) to allow the React frontend to call this API
// This is necessary when the frontend and backend run on different ports
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin() // Allow any origin for testing
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add controllers to handle HTTP requests
// This enables the API controllers we'll create
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Use PascalCase instead of camelCase
    });

// Add the Excel import service
// This service will handle Excel file processing
builder.Services.AddScoped<IExcelImportService, ExcelImportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use HTTPS redirection for security
app.UseHttpsRedirection();

// Use CORS to allow cross-origin requests
app.UseCors("AllowReactApp");

// Map controllers to handle API endpoints
app.MapControllers();

// Ensure the database is created when the application starts
// This will create the database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
