using Application.Service;
using Domain.Models;
using Infrastructure.Database;
using Infrastructure.Database.Repository;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using Newtonsoft.Json;
using NLog.Extensions.Logging;
using TradePointLibrary.Models;
var builder = WebApplication.CreateBuilder(args);

#region Подключение к бд
//��� �������� �������� cd Infrastructure, dotnet ef migrations add Init --startup-project ../TradePointService/
builder.Services.AddDbContext<TradePointContext>(options => options.UseNpgsql(builder.Configuration
    .GetConnectionString("DefaultConnection")));
#endregion
#region Сервисы
#region Логгер
var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("Init TradePointService");
builder.Logging.ClearProviders();
builder.Host.UseNLog();
#endregion
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
//   .AddNegotiate();

//builder.Services.AddAuthorization(options =>
//{
//    // By default, all incoming requests will be authorized according to the default policy.
//    options.FallbackPolicy = options.DefaultPolicy;
//});
builder.Services.AddTransient<ARepo<ALegalEntity>, CounterpartyRepository>();
builder.Services.AddTransient<ARepo<TradePoint>, TradePointRepository>();
builder.Services.AddTransient<ISerializeDeserialize, JSONService>();

#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseAuthorization();

app.MapControllers();

app.Run();
