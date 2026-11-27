using CallCenter.Api.Configuration;
using CallCenter.BLL.Services;
using CallCenter.Common.Exceptions;
using CallCenter.DAL.Configuration.Jwt;
using CallCenter.DAL.Context;
using Encryptacion.Interface;
using Encryptacion.Service;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IDesencryptacionService>(sp => new DesencryptacionService(string.Empty, string.Empty));

// Add services to the container.
string conexionEncriptada = builder.Configuration.GetConnectionString("local") ?? throw new Exception("No se encontró la cadena de conexión."); ;
string conexionLimpia = "";

using (var serviceDesencryption = builder.Services.BuildServiceProvider())
{
    var decryptionService = serviceDesencryption.GetRequiredService<IDesencryptacionService>();
    //jwt
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("ConfigApi"));
    var jwtSettings = builder.Configuration.GetSection("ConfigApi").Get<JwtSettings>();
    var keySecret = builder.Configuration.GetSection("ConfigSecret").Get<JwtSettings>();

    //builder.Services.AddSingleton<IDesencryptacionService>(sp => new DesencryptacionService(jwtSettings.Key,keySecret.Key));
    
    string jwtSettings_key = decryptionService.DesencryptarValor(jwtSettings.Key, keySecret.Key);
    string jwtSettings_Issuer = decryptionService.DesencryptarValor(jwtSettings.Issuer, keySecret.Key);
    string jwtSettings_Audience = decryptionService.DesencryptarValor(jwtSettings.Audience, keySecret.Key);
    conexionLimpia = decryptionService.DesencryptarValor(conexionEncriptada, keySecret.Key);

    var key = Encoding.UTF8.GetBytes(jwtSettings_key);

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero, // ?No permitir tiempo extra
                ValidIssuer = jwtSettings_Issuer,
                ValidAudience = jwtSettings_Audience,
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

}

builder.Services.AddDbContext<AppDbContext>(opts =>
{
    opts.UseSqlServer(conexionLimpia, b => {
        b.MigrationsAssembly(typeof(Program).Assembly.FullName);
        b.UseNetTopologySuite();
    });
});


builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
/*
builder.Services.AddHangfire(config => config
    .UseSqlServerStorage(conexionLimpia));
builder.Services.AddHangfireServer();
builder.Services.AddScoped<AlertaService>();
*/
builder.Services.AddAuthorization();
builder.Services.MyDependencies(builder.Configuration);

builder.Services.AddControllers();
/*
builder.Services.Configure<HttpsRedirectionOptions>(options =>
{
    options.HttpsPort = 443; // Cambia 443 por tu puerto HTTPS real si es diferente
});*/

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder
            .WithOrigins(
            "http://localhost:4200","http://core-dev.grupoconserva.mx", "https://app.conservaconect.conserva.com.mx")//8080
            .AllowCredentials()
            .AllowAnyHeader()
           // .SetIsOriginAllowed(_ => true)
            .AllowAnyMethod();
    });
});


var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ExceptionError ex)
    {
        context.Response.StatusCode = (int)ex.StatusCode;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            message = ex.Message,
            title = ex.Title,
            statusCode = ex.StatusCode
        };

        await context.Response.WriteAsJsonAsync(errorResponse);
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            message = "Ocurrió un error inesperado.",
            detail = ex.Message // Opcional: para desarrollo
        };

        await context.Response.WriteAsJsonAsync(errorResponse);
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();//jwt
app.UseAuthorization();

app.MapControllers();
/*
app.UseHangfireDashboard("/hangfire");
RecurringJob.AddOrUpdate<AlertaService>(
    "revisar-slas",
    s => s.RevisarTicketsProximosAVencer(),
    "0 5 * * *");*/

app.Run();
