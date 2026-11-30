using Application;
using Infrastructure;
using Web;
using Web.Common;

var createClinicAdmin = args.Length == 1 && args[0] == "--create-clinic-admin";
var builder = WebApplication.CreateBuilder(createClinicAdmin ? [] : args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.AddWebServiceCollection();
builder.Services.AddProblemDetails(); // برای Middleware سفارشی لازم نیست

await using var app = builder.Build();

if (createClinicAdmin)
    return await LocalClinicIdentity.CreateAdminAsync(app);

app.UseMiddleware<global::Web.Middleware.ExceptionHandlerMiddleware>();
app.UseStaticFiles();

await app.AddWebAppService().ConfigureAwait(false);
await app.RunAsync();
return 0;

public partial class Program { }
