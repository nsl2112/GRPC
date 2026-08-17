using GrpcGreeterClient;
using Grpc.Net.Client;
using GrpcStock;
using Grpc.Core;
using Google.Protobuf;
using GrpcChat;

using var channel = GrpcChannel.ForAddress("http://localhost:5282");

//Unary
var client = new Greeter.GreeterClient(channel);
var reply = await client.SayHelloAsync(new HelloRequest { Name = "Lam" });
Console.WriteLine($"Greeting: {reply.Message} here are some stock you may be interested in!!!");

//Client streaming
var uploadClient = new Upload.Upload.UploadClient(channel);
var data = new byte[65536];
var random = new Random();
for (int i = 0; i < 65536; i++)
{
    data[i] = (byte)random.Next(0, 255);
}
var sampleChunks = data.Chunk(8);

using var call = uploadClient.UpLoadData();
int chunkCount = 0;
foreach (var chunk in sampleChunks)
{
    await call.RequestStream.WriteAsync(new Upload.DataChunk
    {
        Data = ByteString.CopyFrom(chunk),
        ChunkNumber = chunkCount++
    });
}

await call.RequestStream.CompleteAsync();

var response = await call;
System.Console.WriteLine(response.Message);

//Server streaming
var stockClient = new Stock.StockClient(channel);
using var stocks = stockClient.GetStockPrices(new StockRequest());
await foreach (var reponse in stocks.ResponseStream.ReadAllAsync())
{
    Console.WriteLine($"{reponse.Symbol}: {reponse.Price}");
}

//Bi-direction streaming
var chatClient = new ChatService.ChatServiceClient(channel);
using var chatCall = chatClient.Chat();

var readTask = Task.Run(async () =>
{
    await foreach (var message in chatCall.ResponseStream.ReadAllAsync())
    {
        System.Console.WriteLine($"Received: {message.Text}");
    }
});

var sendTask = Task.Run(async () =>
{
    System.Console.WriteLine($"Start chatting with server.Please type in your message!");
    while (true)
    {
        var input = Console.ReadLine();
        if (string.IsNullOrEmpty(input)) break;

        await chatCall.RequestStream.WriteAsync(new ChatMessage
        {
            Text = input,
            Timestamp = DateTime.UtcNow.ToString()
        });
    }

    await chatCall.RequestStream.CompleteAsync();
});

await Task.WhenAll(readTask, sendTask);

Console.WriteLine("Press any key to exit...");
Console.ReadKey();