using System.Security.Claims;
using System.Text;
using AB;
using AD;
using API.Middleware;
using FL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("BibliotecaEducativa")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:BibliotecaEducativa.");
builder.Services.AddScoped<IBibliotecaRepository>(_ => new SqlServerBibliotecaRepository(connectionString));
builder.Services.AddScoped<IBibliotecaService, BibliotecaService>(); builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
var jwt = builder.Configuration.GetSection("Jwt"); var key = jwt["Key"] ?? throw new InvalidOperationException("Configure Jwt:Key.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new() { ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=jwt["Issuer"],ValidAudience=jwt["Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)) });
builder.Services.AddAuthorization(); builder.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>(); app.UseSwagger(); app.UseSwaggerUI(); app.UseHttpsRedirection(); app.UseCors(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
app.Run();
