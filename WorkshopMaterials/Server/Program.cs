using Server;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<MaterialGrpcService>();
app.MapGet("/", () => "gRPC MaterialService đang chạy.");

app.Run();
