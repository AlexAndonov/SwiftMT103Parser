using NLog.Web;
using SwiftMT103Parser.Data;
using SwiftMT103Parser.Parsing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Logging.ClearProviders();
builder.Host.UseNLog();

var connectionString = "Data Source=swift.db";
builder.Services.AddSingleton(new Repository(connectionString));
builder.Services.AddSingleton<MT103Parser>();

var app = builder.Build();

app.Services.GetRequiredService<Repository>().InitializeDatabase();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
