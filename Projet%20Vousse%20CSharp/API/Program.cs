using Service;
using DTO;
using DAL.Modeles;

var builder = WebApplication.CreateBuilder(args);

// Configuration explicite pour IIS
builder.WebHost.UseIIS();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IVousse_Service, Vousse_Service>();
builder.Services.AddSingleton<VousseContext>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();