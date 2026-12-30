// <copyright file="GetBulkOperationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="GetBulkOperationQuery"/>.</summary>
/// <param name="reader">The operations.</param>
public sealed class GetBulkOperationQueryHandler(BulkOperationReader reader) : IRequestHandler<GetBulkOperationQuery, BulkOperationDto>
{
    /// <inheritdoc/>
    public Task<BulkOperationDto> Handle(GetBulkOperationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkOperationDto> HandleCoreAsync(GetBulkOperationQuery request, CancellationToken cancellationToken)
    {
        var operation = await reader.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(operation, cancellationToken).ConfigureAwait(false);
    }
}
