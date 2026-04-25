using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar Swagger con autenticación JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Course Enrollment API", Version = "v1" });
    
    // Configurar JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Usar SQLite para desarrollo (no requiere instalación)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=courses.db"));

// Configurar Autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "TuClaveSuperSeguraDeMinimo32CaracteresLargos123!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "CourseApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "CourseClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:3000", "http://localhost:5173")
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Course Enrollment API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Crear base de datos y seed de datos
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Crear la base de datos
    dbContext.Database.EnsureCreated();
    
    // Seed data si está vacío
    if (!dbContext.Courses.Any())
    {
        dbContext.Courses.AddRange(
            new Course
            {
                Title = "Fundamentos de Programación",
                Description = "Aprende los fundamentos de la programación con C#",
                Category = "Programación",
                Level = "Beginner",
                Instructor = "Dr. Juan Pérez",
                Duration = 40,
                Price = 99.99m,
                Syllabus = "1. Introducción a la lógica\n2. Variables y tipos de datos\n3. Estructuras de control\n4. Funciones\n5. Proyecto final"
            },
            new Course
            {
                Title = "ASP.NET Core Avanzado",
                Description = "Desarrollo web profesional con ASP.NET Core",
                Category = "Web Development",
                Level = "Advanced",
                Instructor = "Dra. María García",
                Duration = 60,
                Price = 149.99m,
                Syllabus = "1. Arquitectura MVC\n2. Web API RESTful\n3. Entity Framework\n4. Seguridad y JWT\n5. Despliegue en Azure"
            },
            new Course
            {
                Title = "React para Principiantes",
                Description = "Construye aplicaciones modernas con React",
                Category = "Frontend",
                Level = "Beginner",
                Instructor = "Ing. Carlos López",
                Duration = 35,
                Price = 79.99m,
                Syllabus = "1. Introducción a React\n2. Componentes y props\n3. Estado y eventos\n4. Hooks\n5. React Router"
            }
        );
        
        dbContext.SaveChanges();
    }
}

app.Run();