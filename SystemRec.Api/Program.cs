using Microsoft.EntityFrameworkCore;
using SystemRec.Infrastructure.Persistence.Context;
using System.Text.Json.Serialization;
using SystemRec.Core.Interfaces;
using SystemRec.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
       
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });


builder.Services.AddDbContext<SystemRecDbContext>(options =>
    options.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb;
                           Initial Catalog=SystemRecDB;
                           Integrated Security=true;
                           MultipleActiveResultSets=true")
           .UseLazyLoadingProxies());


// Add UnitOfWork and Generic Repository Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));


//  Register AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();
