using ExamApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "AllowAngularApp";

// ---------- Services ----------

builder.Services.AddControllers();

// OpenAPI document (built-in .NET 10) — served at /openapi/v1.json
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(
            builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? ["http://localhost:4200"])
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// TODO (Phase 3): builder.Services.AddScoped<IQuestionService, QuestionService>();

var app = builder.Build();

// ---------- HTTP pipeline ----------

if (app.Environment.IsDevelopment())
{
    // สร้าง/อัปเดต schema ให้อัตโนมัติตอนรัน dev — ไม่ต้องสั่ง dotnet ef database update เอง
    using (var scope = app.Services.CreateScope())
    {
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
    }

    app.MapOpenApi();

    // Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Thaibev Exam API v1");
        options.DocumentTitle = "Thaibev Exam API";
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors(CorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
