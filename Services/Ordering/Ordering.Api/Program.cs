using Asp.Versioning;
using Ordering.Api.Extensions;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// Add services to the container.
//Register Versioning
builder.Services.AddApiVersioning(Options => {
    Options.DefaultApiVersion = new ApiVersion(1, 0);
    Options.AssumeDefaultVersionWhenUnspecified = true;
    Options.ReportApiVersions = true;
});
builder.Services.AddOpenApi();
//Add Swagger Services
builder.Services.AddEndpointsApiExplorer();//برای پشتیبانی از endpointها
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Basket.Api", Version = "v1", Description = "Basket Api" });
});
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();
//Migration on DB
app.MigrationDatabase<OrderContext>((context, services) =>
{
    //services.GetService<ILogger<OrderSeedData>>();
    OrderSeedData.SeedAsync(context).Wait();
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseSwagger();//فهعالسازی Swagger
    app.UseSwaggerUI();//فعالسازی رابط گرافیکی UI Swagger
}

app.UseAuthorization();

app.MapControllers();

app.Run();
