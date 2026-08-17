using System;
using Grpc.Core;
using GrpcStock;

namespace GrpcGreeter;

public class StockService : Stock.StockBase
{
    public override async Task GetStockPrices(StockRequest request, IServerStreamWriter<StockResponse> responseStream, ServerCallContext context)
    {
        var stocks = new[] { "AAPL", "GOOGL", "MSFT", "AMZN" };
        var random = new Random();

        for (int i = 0; i < 10; i++)
        {
            foreach (var stock in stocks)
            {
                await responseStream.WriteAsync(new StockResponse
                {
                    Symbol = stock,
                    Price = (uint)random.Next(100, 500),
                });
            }

            await Task.Delay(1000);

            if (context.CancellationToken.IsCancellationRequested)
            {
                return;
            }
        }
    }
}
