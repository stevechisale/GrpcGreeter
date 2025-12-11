//using GrpcGreeter.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddGrpc();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//app.MapGrpcService<GreeterService>();
//app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

//app.Run();

using GrpcGreeter.Services;

var builder = WebApplication.CreateBuilder(args);

//add grpc services
builder.Services.AddGrpc();
var app = builder.Build();

//confugure gRPC service
app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "Communication with qRCP endpoints must be made through a gRPC client.");
//configure to run on HTTP (for development)
app.Urls.Add("http://localhost:5225");
app.Run();