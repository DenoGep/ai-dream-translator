using DreamTranslatorApi.Data;
using DreamTranslatorApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ⭐ CORS POLICY EKLİYORUZ
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "http://127.0.0.1:5500",   // Live Server veya VS Code
                "http://localhost:5500",
                "http://localhost:3000",   // React kullanıyorsan
                "https://localhost:3000",
                "http://localhost", 
                "https://localhost",
                "http://127.0.0.1",
                "file://",
                "https://mydreamtranslator-frontend.azurestaticapps.net",
                "https://dreamtranslatorstatic.z36.web.core.windows.net"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// 1) Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2) DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3) Gemini service (typed HttpClient + DI)
builder.Services.AddHttpClient<GeminiDreamService>();

// 4) MVC / Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// CORS’UN ETKİNLEŞTİRİLDİĞİ YER
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();