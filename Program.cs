using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using Threem.File.UploaderKit;
using UploaderKitTestApi;

var builder = WebApplication.CreateBuilder(args);

var settings = builder.Configuration.GetSection("FileUploader").Get<FileUploaderSettings>();

// Add services to the container
builder.Services.AddControllers();

// Configure File Uploader with automatic setup
builder.Services.AddFileUploader(settings);

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "UploaderKit API",
        Version = "v1",
        Description = "API for file upload operations"
    });

    // Add file upload (IFormFile) support
    c.OperationFilter<SwaggerFileOperationFilter>();

    // This might help with form data issues
    c.EnableAnnotations();
    //c.AddServer(new OpenApiServer() { Url = "/" });
    // Fix for 500 error (ignore obsolete warnings)
    c.IgnoreObsoleteActions();
    c.IgnoreObsoleteProperties();
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

   
}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "UploaderKit API v1");
    c.RoutePrefix = "swagger";
    c.DisplayRequestDuration();
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

 