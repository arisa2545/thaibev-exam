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

// TODO (Phase 2): builder.Services.AddDbContext<AppDbContext>(...)
// TODO (Phase 3): builder.Services.AddScoped<IQuestionService, QuestionService>();

var app = builder.Build();

// ---------- HTTP pipeline ----------

if (app.Environment.IsDevelopment())
{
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
