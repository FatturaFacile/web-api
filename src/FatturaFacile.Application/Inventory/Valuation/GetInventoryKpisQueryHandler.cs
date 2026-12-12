// <copyright file="GetInventoryKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="GetInventoryKpisQuery"/>.
/// </summary>
/// <param name="calculator">The KPI calculator.</param>
public sealed class GetInventoryKpisQueryHandler(InventoryKpiCalculator calculator) : IRequestHandler<GetInventoryKpisQuery, InventoryKpisDto>
{
    /// <inheritdoc/>
    public Task<InventoryKpisDto> Handle(GetInventoryKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return calculator.CalculateAsync(
            DateOnly.FromDateTime(request.From.Value!.Value),
            DateOnly.FromDateTime(request.To.Value!.Value),
            request.WarehouseId.Value,
            request.DeadStockDays.Value!.Value,
            cancellationToken);
    }
}
