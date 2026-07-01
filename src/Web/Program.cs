var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "net-bp-sln (buildpack, .sln Web+Core, entry-point belirsizligi)");
app.Run();
