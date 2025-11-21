using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using eliminar2.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<eliminar2Context>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("eliminar2Context") ?? throw new InvalidOperationException("Connection string 'eliminar2Context' not found.")));

// Add services to the container.
builder.WebHost.UseUrls("http://0.0.0.0:8080");



builder.Services.AddControllers();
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
