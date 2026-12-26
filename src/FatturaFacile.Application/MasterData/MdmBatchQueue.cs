// <copyright file="MdmBatchQueue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Threading.Channels;

namespace FatturaFacile.Application.MasterData;

/// <summary>The in-process queue of the batches; queued work is lost on restart.</summary>
public sealed class MdmBatchQueue
{
    private readonly Channel<MdmBatchJob> _channel = Channel.CreateBounded<MdmBatchJob>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.DropWrite,
    });

    /// <summary>Queues a batch.</summary>
    /// <param name="job">The batch.</param>
    public void Enqueue(MdmBatchJob job) => _ = _channel.Writer.TryWrite(job);

    /// <summary>Reads the batches as they arrive.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batches.</returns>
    public IAsyncEnumerable<MdmBatchJob> ReadAllAsync(CancellationToken cancellationToken) => _channel.Reader.ReadAllAsync(cancellationToken);
}
