using Microsoft.EntityFrameworkCore;
using SubscriptionDashboard.API.Data;
using SubscriptionDashboard.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework with in-memory database for development
// For production with MySQL, uncomment the MySQL section and comment this out
builder.Services.AddDbContext<SubscriptionContext>(options =>
    options.UseInMemoryDatabase("SubscriptionDashboard"));

// For production with MySQL, use this instead:
/*
builder.Services.AddDbContext<SubscriptionContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"), 
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));
*/

// Add our custom services
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Run on port 5000
app.Run("http://localhost:5000");