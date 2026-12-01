using FinTrack.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
var dbConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var JwtOptions = builder.Configuration.GetSection("Jwt");
var Issuer = JwtOptions.GetValue<string>("Issuer");
var Audience = JwtOptions.GetValue<string>("Audience");


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseMiddleware<RequestLoggingMiddleware>();


app.MapControllers();

app.Run();
