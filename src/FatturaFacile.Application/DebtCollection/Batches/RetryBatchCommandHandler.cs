// <copyright file="RetryBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Handles <see cref="RetryBatchCommand"/>.</summary>
/// <param name="dispatcher">The batch dispatcher.</param>
/// <param name="reader">The batch reader.</param>
public sealed class RetryBatchCommandHandler(BatchDispatcher dispatcher, BatchReader reader) : IRequestHandler<RetryBatchCommand, BatchDto>
{
    /// <inheritdoc/>
    public Task<BatchDto> Handle(RetryBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BatchDto> HandleCoreAsync(RetryBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await dispatcher.RetryAsync(batch, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
