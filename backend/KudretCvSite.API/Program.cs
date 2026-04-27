using System.Text;
using KudretCvSite.Core.Interfaces;
using KudretCvSite.Infrastructure.Data;
using KudretCvSite.Infrastructure.Repositories;
using KudretCvSite.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repository and UnitOfWork
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

var app = builder.Build();

// Apply migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();

    // Seeding Default Data if empty
    if (!dbContext.Skills.Any())
    {
        dbContext.Skills.AddRange(new List<KudretCvSite.Core.Entities.Skill>
        {
            // Frontend
            new() { Name = "React.js", Percentage = 90, Category = "Frontend Development", DisplayOrder = 1 },
            new() { Name = "JavaScript (ES6+)", Percentage = 85, Category = "Frontend Development", DisplayOrder = 2 },
            new() { Name = "HTML5 / CSS3", Percentage = 95, Category = "Frontend Development", DisplayOrder = 3 },
            
            // Backend
            new() { Name = "C#", Percentage = 92, Category = "Backend Development", DisplayOrder = 4 },
            new() { Name = ".NET 8.0 / ASP.NET Core", Percentage = 90, Category = "Backend Development", DisplayOrder = 5 },
            new() { Name = "PHP", Percentage = 75, Category = "Backend Development", DisplayOrder = 6 },

            // Database & Tools
            new() { Name = "MSSQL", Percentage = 85, Category = "Database & Tools", DisplayOrder = 7 },
            new() { Name = "Git / Version Control", Percentage = 88, Category = "Database & Tools", DisplayOrder = 8 },
            new() { Name = "Postman (API Testing)", Percentage = 80, Category = "Database & Tools", DisplayOrder = 9 },

            // Technical Skills
            new() { Name = "Web Performance Optimization", Percentage = 82, Category = "Technical Skills & Concepts", DisplayOrder = 10 },
            new() { Name = "System Health Monitoring", Percentage = 78, Category = "Technical Skills & Concepts", DisplayOrder = 11 },
            new() { Name = "Agile / Scrum Methodologies", Percentage = 85, Category = "Technical Skills & Concepts", DisplayOrder = 12 },
            
            // Languages
            new() { Name = "Türkçe (Anadil)", Percentage = 100, Category = "Konuştuğu Diller", DisplayOrder = 13 },
            new() { Name = "İngilizce (B2)", Percentage = 75, Category = "Konuştuğu Diller", DisplayOrder = 14 }
        });
    }

    if (!dbContext.Projects.Any())
    {
        dbContext.Projects.AddRange(new List<KudretCvSite.Core.Entities.Project>
        {
            new() { 
                Title = "E-Commerce Microservices", 
                Description = "A scalable e-commerce platform built with .NET 8, RabbitMQ, and React. Features real-time inventory and highly available payment gateways.",
                ThumbnailUrl = "https://images.unsplash.com/photo-1557821552-17105176677c?q=80&w=1000",
                Tags = ".NET 8, React, RabbitMQ, Redis",
                DisplayOrder = 1
            },
            new() { 
                Title = "Real-time Chat App", 
                Description = "Instant messaging application using SignalR and Redis for high concurrency. Supports media uploads via Cloudinary.",
                ThumbnailUrl = "https://images.unsplash.com/photo-1611162617474-5b21e879e113?q=80&w=1000",
                Tags = "SignalR, Redis, Zustand, Tailwind",
                DisplayOrder = 2
            }
        });
    }

    if (!dbContext.Experiences.Any())
    {
        dbContext.Experiences.AddRange(new List<KudretCvSite.Core.Entities.Experience>
        {
            new() { 
                Title = "Senior Full Stack Developer", 
                Company = "Tech Solutions Inc.", 
                StartDate = "2023", 
                EndDate = "Günümüz", 
                IsCurrent = true,
                Description = "Legacy monolith sistemlerin .NET 8 Microservices mimarisine geçişine liderlik ettim. React 18 ile complex state yapısına sahip arayüzler tasarladım."
            },
            new() { 
                Title = "Backend Developer", 
                Company = "Digital Innovators", 
                StartDate = "2021", 
                EndDate = "2023", 
                IsCurrent = false,
                Description = "Yüksek performanslı RESTful API'ler geliştirdim. SQL Server sorgularını optimize ederek response sürelerini %40 oranında düşürdüm."
            }
        });
    }

    if (!dbContext.UserProfiles.Any())
    {
        dbContext.UserProfiles.Add(new KudretCvSite.Core.Entities.UserProfile
        {
            FullName = "Serhat Çatal",
            Title = "Senior Full Stack Developer",
            Bio = "Tutkulu bir yazılım geliştirici olarak .NET 8 ve React teknolojileri ile modern, ölçeklenebilir ve kullanıcı dostu uygulamalar geliştiriyorum. 3D web deneyimleri ve mikroservis mimarileri üzerine yoğunlaşıyorum.",
            Email = "serhat@example.com",
            Location = "Istanbul, Turkey",
            PhotoUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?q=80&w=1000"
        });
    }

    dbContext.SaveChanges();
}

// Configure the HTTP request pipeline.
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(options => 
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "KudretCvSite API v1");
});


app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
