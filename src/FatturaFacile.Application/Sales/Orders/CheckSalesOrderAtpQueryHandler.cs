// <copyright file="CheckSalesOrderAtpQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="CheckSalesOrderAtpQuery"/> (Laravel "AtpCtpCalculationService::check"). A product without inventory
/// tracking is always promisable today for the whole quantity, and that is every product until the inventory slice is
/// ported: the answer echoes the warehouse that was named and never reports a shortage, an ATP date in the future or a CTP date.
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class CheckSalesOrderAtpQueryHandler(IDateTimeProvider clock)
    : IRequestHandler<CheckSalesOrderAtpQuery, IReadOnlyList<AtpCheckResultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AtpCheckResultDto>> Handle(CheckSalesOrderAtpQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        IReadOnlyList<AtpCheckResultDto> results = [.. (request.Lines ?? []).Select(line => ToResult(line, request.WarehouseId, today))];
        return Task.FromResult(results);
    }

    private static AtpCheckResultDto ToResult(AtpCheckLineInput line, Guid? requestWarehouse, DateOnly today)
    {
        var required = Math.Round(line.Quantity ?? 0m, AtpWireValues.QuantityDecimals, MidpointRounding.AwayFromZero);
        return new AtpCheckResultDto(
            line.ProductId ?? Guid.Empty,
            line.WarehouseId ?? requestWarehouse,
            required,
            AvailableNowQty: required,
            ShortageQty: 0m,
            EarliestAtpDate: today,
            CtpEstimatedDate: null,
            AtpWireValues.AvailableOnTime,
            AtpWireValues.FullImmediate,
            StockRelevant: false);
    }
}
