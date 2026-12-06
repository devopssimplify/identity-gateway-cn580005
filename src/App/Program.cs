var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/healthz", () => "ok");
app.MapGet("/", () => Results.Json(ServiceInfo.Get()));

app.Run();

public static class ServiceInfo
{
    public const string Name = "identity-gateway-cn580005";
    public static object Get() => new { service = Name, tech = "dotnet", networkCode = "CN580005", version = "1.0.0" };
}
