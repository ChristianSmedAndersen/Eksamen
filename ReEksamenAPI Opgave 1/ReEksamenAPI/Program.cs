using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReEksamenAPI.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ReEksamenAPIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReEksamenAPIContext")));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
