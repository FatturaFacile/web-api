// <copyright file="GetSerialGraphQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetSerialGraphQuery"/>.
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="builder">The serial graph builder.</param>
public sealed class GetSerialGraphQueryHandler(IRepository<StockSerialNumber> serials, SerialGraphBuilder builder)
    : IRequestHandler<GetSerialGraphQuery, LotGraphDto>
{
    /// <inheritdoc/>
    public Task<LotGraphDto> Handle(GetSerialGraphQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotGraphDto> HandleCoreAsync(GetSerialGraphQuery query, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), query.Id);
        return await builder.BuildAsync(serial, query.Direction, cancellationToken).ConfigureAwait(false);
    }
}
