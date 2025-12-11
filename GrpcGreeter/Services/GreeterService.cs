
using Grpc.Core;
using GrpcGreeterServer;

namespace GrpcGreeter.Services;

public class GreeterService : Greeter.GreeterBase
{
    private readonly ILogger<GreeterService> _logger;
    public GreeterService(ILogger<GreeterService> logger)
    {
        _logger = logger;
    }
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Recieved greeting request for: {Name}", request.Name);

        var responses = new[]
    {
        $"Hello, {request.Name}! Welcome to gRPC!",
        $"Greetings, {request.Name}! Nice to meet you!",
        $"Hi there, {request.Name}! How are you doing?",
        $"Hey, {request.Name}! Thanks for using our gRPC service!",
        $"Good day, {request.Name}! Hope you are having a great time!"
    };
        var random = new Random();
        var message = responses[random.Next(responses.Length)];

        return Task.FromResult(new HelloReply
    {
            Message = message
    });
    

    
}
}