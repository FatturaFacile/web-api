// <copyright file="GetStockSerialQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="GetStockSerialQuery"/> (the legacy "StockSerialController::show").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class GetStockSerialQueryHandler(IRepository<StockSerialNumber> serials, StockSerialDtoBuilder builder)
    : IRequestHandler<GetStockSerialQuery, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(GetStockSerialQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(GetStockSerialQuery request, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), request.Id);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
