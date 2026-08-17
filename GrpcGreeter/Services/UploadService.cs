using System;
using Grpc.Core;
using Upload;

namespace GrpcGreeter;

public class UploadService : Upload.Upload.UploadBase
{
    public override async Task<UploadResponse> UpLoadData(IAsyncStreamReader<DataChunk> requestStream, ServerCallContext context)
    {
        var totalBytes = 0;
        var chunkCount = 0;

        await foreach (var chunk in requestStream.ReadAllAsync())
        {
            totalBytes += chunk.Data.Length;
            chunkCount++;

            System.Console.WriteLine($"Received chunk: {chunkCount}: {chunk.Data.Length} bytes");
        }

        return new UploadResponse
        {
            TotalBytes = totalBytes,
            ChunkCount = chunkCount,
            Success = true,
            Message = $"Successfully uploaded {totalBytes} bytes in {chunkCount} chunks",
        };
    }
}
