using Anserem.Mail;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CopyRuleProcessor>();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
