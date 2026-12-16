// <copyright file="GetBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Handles <see cref="GetBatchQuery"/>.</summary>
/// <param name="reader">The batch reader.</param>
public sealed class GetBatchQueryHandler(BatchReader reader) : IRequestHandler<GetBatchQuery, BatchDto>
{
    /// <inheritdoc/>
    public Task<BatchDto> Handle(GetBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BatchDto> HandleCoreAsync(GetBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
