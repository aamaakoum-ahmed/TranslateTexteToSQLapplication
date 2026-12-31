using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Data;
using TranslateToSql.Api.AuthentificationDeBase.Repositories;
using TranslateToSql.Api.AuthentificationDeBase.Services;
using Microsoft.Extensions.Caching.Memory;
using TranslateToSql.Api.Schema.Services;
using TranslateToSql.Api.Translate.Data;
using TranslateToSql.Api.Translate.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var cs = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AuthDbContext>(o => o.UseMySql(cs, ServerVersion.AutoDetect(cs)));
// enregistrement de LogDbConext & LogRepository 
var logCs = builder.Configuration.GetConnectionString("LogConnection")!;
builder.Services.AddDbContext<LogDbContext>(o => o.UseMySql(logCs, ServerVersion.AutoDetect(logCs)));
// Fin Ajout 

var propCs = builder.Configuration.GetConnectionString("PropositionsConnection")!;


builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<LogRepository>(); // enregistrement dans le service
builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<ISchemaService, SchemaService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddCors(o => o.AddPolicy("Angular", p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddDbContext<PropositionsDbContext>(o =>
    o.UseMySql(propCs, ServerVersion.AutoDetect(propCs)));
builder.Services.AddScoped<PgExecutor>();
builder.Services.AddScoped<ITranslateService, TranslateService>();

builder.Services.AddHttpClient<ITranslateService, TranslateService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(180);
});

var app = builder.Build();
app.UseCors("Angular");
app.MapControllers();
app.Run();