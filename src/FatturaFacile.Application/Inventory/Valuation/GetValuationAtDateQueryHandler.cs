// <copyright file="GetValuationAtDateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="GetValuationAtDateQuery"/>: values the stock as it stood at the end of the day (UTC).
/// </summary>
/// <param name="reporter">The valuation reporter.</param>
public sealed class GetValuationAtDateQueryHandler(StockValuationReporter reporter) : IRequestHandler<GetValuationAtDateQuery, ValuationReportDto>
{
    /// <inheritdoc/>
    public Task<ValuationReportDto> Handle(GetValuationAtDateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var endOfDay = DateTime.SpecifyKind(request.Date.Value!.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
        var forced = ValuationMethods.Normalize(request.ValuationMethod.Value);
        return reporter.ReportAsync(endOfDay, request.WarehouseId.Value, forced, cancellationToken);
    }
}
