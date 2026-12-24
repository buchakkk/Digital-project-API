using System.Text;
using DigitalProjectAPI.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;

Encoding.RegisterProvider(
    CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Digital Project API",
        Version = "v1",
        Description = "Веб-сервис оценки стоимости и рентабельности digital-проекта. " +
                      "Позволяет получать Excel-шаблон, рассчитывать стоимость работ, " +
                      "дополнительные расходы, прибыль и рентабельность проекта."
    });

    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddTransient<ExcelService>();
builder.Services.AddHttpClient<CalculationService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(
            "https://digitalcost.netlify.app",
            "https://digital-cost-frontend.onrender.com")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");
app.MapControllers();

app.Run();