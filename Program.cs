using LojaApi.Data; // importa a pasta data, onde eta o DbContext
using Microsoft.EntityFrameworkCore; // libera o UseSqlServer

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<LojaDbContext>(options =>
{
    // pega a connection string do appsetting.json 
    options.UseSqlServer(builder.Configuration.GetConnectionString("LojaDb"));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
