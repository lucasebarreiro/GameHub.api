using GameHub.api.Data;
using GameHub.api.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer; //Permite leer el header, Authorization: Bearer TOKEN, Extrae el JWT, Valida automaticamente
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//Swagger
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen();

//JWT
var jwtSettings = builder.Configuration.GetSection("Jwt"); //Esto lee la seccion del appsettings
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!); // Lo que esta en la variable de arriba, agarra la KEY y la pasa de string a un array de bytes (! sabemos que no es null)
builder.Services.AddAuthentication(options =>
{
    //Cuando alguien venga con un request, por defecto use JWT Bearer
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; //Como identificamos al usuario
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; //Que hacer si no esta autenticado
})
.AddJwtBearer(options => //Esto define las reglas de validacion del token
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true, //Valida que iss:user coincida con ValidIssuer = jwtSettings["Issuer"] si no coincide, 401
        ValidateAudience = true, //Verifia aud:UserRolesApiUser. Evita que el token se use en otra API
        ValidateLifetime = true, // Valida que el token no este expirado
        ValidateIssuerSigningKey = true, // Valida que la firma del token sea valida
        //DAtos esperados
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key)
    };  
});


builder.Services.AddAuthorization();
builder.Services.AddScoped<JwtTokenGenerator>(); //Inyecta el servicio para generar tokens

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
