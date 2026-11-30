using Application;
using Infrastructure;
using Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.AddWebServiceCollection();
builder.Services.AddProblemDetails(); // برای Middleware سفارشی لازم نیست

var app = builder.Build();

app.UseMiddleware<global::Web.Middleware.ExceptionHandlerMiddleware>();
app.UseStaticFiles();

await app.AddWebAppService().ConfigureAwait(false);
await app.RunAsync();
