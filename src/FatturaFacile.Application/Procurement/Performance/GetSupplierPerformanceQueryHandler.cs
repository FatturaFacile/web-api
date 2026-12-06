// <copyright file="GetSupplierPerformanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Computes the performance figures of a supplier (Laravel "SupplierQualificationController::performance").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="calculator">The performance calculator.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetSupplierPerformanceQueryHandler(SupplierAccess access, SupplierPerformanceCalculator calculator, ITenantCalendar calendar)
    : IRequestHandler<GetSupplierPerformanceQuery, SupplierPerformanceDto>
{
    /// <inheritdoc />
    public Task<SupplierPerformanceDto> Handle(GetSupplierPerformanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierPerformanceDto> HandleCoreAsync(GetSupplierPerformanceQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var period = ProcurementPeriod.Resolve(request.Input, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        var metrics = await calculator.MetricsAsync(supplier, period, cancellationToken).ConfigureAwait(false);
        return SupplierPerformanceDto.From(metrics);
    }
}
