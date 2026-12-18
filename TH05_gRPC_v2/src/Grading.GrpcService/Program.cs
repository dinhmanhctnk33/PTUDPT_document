using Grading.GrpcService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GradingService>();
app.MapGet("/", () => "Grading.GrpcService is running. Use a gRPC client to communicate with the service.");

app.Run();
