using FileSanitizer.Api.Services;
using FileSanitizer.Api.Services.Formats;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add new sanitizer formats here
builder.Services.AddSingleton<ISanitizer, AbcSanitizer>();

builder.Services.AddSingleton<IFileFormatDetector, FileFormatDetector>();
builder.Services.AddSingleton<SanitizationService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
