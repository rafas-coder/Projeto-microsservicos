using Microsoft.EntityFrameworkCore;
using ProjetoMicrosservicos.ProductApi.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var PostgresConnection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(PostgresConnection)
        .UseSnakeCaseNamingConvention()
 );

builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration.GetSection("AutoMapperLicense").Value, typeof(Program).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
