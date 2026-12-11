// <copyright file="LookupStockSerialQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="LookupStockSerialQuery"/> (the legacy "StockSerialController::warrantyLookup").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class LookupStockSerialQueryHandler(IRepository<StockSerialNumber> serials, StockSerialDtoBuilder builder)
    : IRequestHandler<LookupStockSerialQuery, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(LookupStockSerialQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(LookupStockSerialQuery query, CancellationToken cancellationToken)
    {
        StockSerialNumber? serial;
        if (query.Id.Value is { } id)
        {
            serial = await serials.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), id);
        }
        else
        {
            var text = query.SerialNumber.Value!.Trim();
            serial = (await serials.ListAsync(s => s.SerialNumber == text, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).FirstOrDefault()
                ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), text);
        }

        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
