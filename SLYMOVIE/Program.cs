using Scalar.AspNetCore;
using SLYMOVIE.Extentions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.GetServices(builder.Configuration);

var app = builder.Build();

// این ترتیب خیلی مهمه! هیچی جابجا نکن
app.UseHttpsRedirection();
app.UseAuthentication();   // حتماً قبل از UseAuthorization
app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();  // برای تولید openapi.json

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("SLY Movie API")
            .WithTheme(ScalarTheme.Kepler)
            .WithDarkMode(true)
            .WithDarkModeToggle(false)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);


        options.AddPreferredSecuritySchemes("Bearer");
        options.AddHttpAuthentication("Bearer", bearer =>
        {
            bearer.Token = "paste your token here";  
        });
    });
}

app.Run();