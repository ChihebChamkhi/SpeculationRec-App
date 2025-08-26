using Microsoft.EntityFrameworkCore;
using SystemRec.Infrastructure.Persistence.Context;
using System.Text.Json.Serialization;
using SystemRec.Core.Interfaces;
using SystemRec.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Controllers & JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Database Context
builder.Services.AddDbContext<SystemRecDbContext>(options =>
    options.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;
                           Initial Catalog=SystemRecDB;
                           Integrated Security=true;
                           MultipleActiveResultSets=true")
           .UseLazyLoadingProxies());

// UnitOfWork & Generic Repository
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// Configure Kestrel to listen on both HTTP and HTTPS
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5015); // HTTP
    options.ListenLocalhost(7111, listenOptions =>
    {
        listenOptions.UseHttps(); // HTTPS
    });
});

var app = builder.Build();

// Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Optional: HTTPS redirection (comment out during Postman dev testing if needed)
// app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
