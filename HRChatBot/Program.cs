using HRChatBot.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<OpenAIService>();

builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapControllers();

app.Run();
