using Microsoft.AspNetCore.Server.Kestrel.Core;
using Server;

var builder = WebApplication.CreateBuilder(args);
// Cấu hình Kestrel lắng nghe HTTP/2 không mã hóa trên cổng 5000 (hoặc cổng bạn muốn)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000, o => o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<MaterialGrpcService>();
app.MapGet("/", () => "gRPC MaterialService đang chạy.");

app.Run();
