using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GimnasioApi.Datos;
using GimnasioApi.Middleware;
using GimnasioApi.Repositorios;

// Librerías necesarias para trabajar con JWT
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Agregamos los servicios para trabajar con los controladores
builder.Services.AddControllers();

// Configuramos la conexión con la base de datos SQL Server
builder.Services.AddDbContext<GimnasioContext>(opciones =>
    opciones.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Registramos el repositorio de socios
builder.Services.AddScoped<SocioRepository>();

// Registramos el repositorio de membresías
builder.Services.AddScoped<MembresiaRepository>();

// Registramos el repositorio de membresías asignadas a los socios
builder.Services.AddScoped<SocioMembresiaRepository>();

// Registramos el repositorio de entrenadores
builder.Services.AddScoped<EntrenadorRepository>();

// Registramos el repositorio para administrar entrenadores
builder.Services.AddScoped<AdministradorEntrenadorRepository>();

// Registramos el repositorio para asignar socios a entrenadores
builder.Services.AddScoped<SocioEntrenadorRepository>();

// Registramos el repositorio de rutinas
builder.Services.AddScoped<RutinaRepository>();

// Registramos el repositorio de ejercicios
builder.Services.AddScoped<EjercicioRepository>();

// Obtenemos los datos de configuración del JWT
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;
var jwtDuration = builder.Configuration.GetValue<int>("Jwt:DurationInMinutes");

// Creamos la clave que se utilizará para firmar los tokens
var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey)
);

// Configuramos la autenticación mediante JWT
builder.Services
    .AddAuthentication(opciones =>
    {
        opciones.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        opciones.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;

        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey,
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };
    });

// Agregamos el servicio que generará los tokens
builder.Services.AddSingleton(new TokenService(
    signingKey,
    jwtIssuer,
    jwtAudience,
    jwtDuration
));

// Configuramos OpenAPI para documentar la API
builder.Services.AddOpenApi();

var app = builder.Build();

// Activamos el middleware para controlar las excepciones
app.UseMiddleware<MiddlewareExcepciones>();

// Configuramos el comportamiento de la aplicación
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Primero verificamos la autenticación del usuario
app.UseAuthentication();

// Después verificamos los permisos del usuario
app.UseAuthorization();


// Indicamos que se utilicen los controladores

app.MapControllers();

 app.Run();


