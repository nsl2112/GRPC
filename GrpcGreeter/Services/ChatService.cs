using System;
using Grpc.Core;
using GrpcChat;

namespace GrpcGreeter;

public class ChatService : GrpcChat.ChatService.ChatServiceBase
{
    public override async Task Chat(IAsyncStreamReader<ChatMessage> requestStream,
                                    IServerStreamWriter<ChatMessage> responseStream,
                                    ServerCallContext context)
    {
        var readTask = Task.Run(async () =>
        {
            await foreach (var message in requestStream.ReadAllAsync())
            {
                System.Console.WriteLine($"Received: {message.Text}");

                await responseStream.WriteAsync(new ChatMessage
                {
                    Text = $"[Broadcast] {message.Text}",
                    Timestamp = DateTime.UtcNow.ToString()
                });
            }
        });

        var sendTask = Task.Run(async () =>
        {
            while (!context.CancellationToken.IsCancellationRequested)
            {
                await responseStream.WriteAsync(new ChatMessage
                {
                    Text = $"[Server] Hello!",
                    Timestamp = DateTime.UtcNow.ToString()
                });

                await Task.Delay(3000);
            }
        });

        await Task.WhenAll(readTask, sendTask);
    }
}
