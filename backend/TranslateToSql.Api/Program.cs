using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Data;
using TranslateToSql.Api.AuthentificationDeBase.Repositories;
using TranslateToSql.Api.AuthentificationDeBase.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var cs = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AuthDbContext>(o => o.UseMySql(cs, ServerVersion.AutoDetect(cs)));
// enregistrement de LogDbConext & LogRepository 
var logCs = builder.Configuration.GetConnectionString("LogConnection")!;
builder.Services.AddDbContext<LogDbContext>(o => o.UseMySql(logCs, ServerVersion.AutoDetect(logCs)));
// Fin Ajout 

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<LogRepository>(); // enregistrement dans le service

builder.Services.AddCors(o => o.AddPolicy("Angular", p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("Angular");
app.MapControllers();
app.Run();