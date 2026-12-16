using Ordering.Application;
using Ordering.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

////Start Mapster
////کلاسهایی که IRegister رو پیاده سازی کرده اند
//var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
//typeAdapterConfig.Scan(typeof(OrderMapper).Assembly);

//builder.Services.AddSingleton(typeAdapterConfig);
//builder.Services.AddScoped<IMapper, Mapper>();
////End Mapster
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
