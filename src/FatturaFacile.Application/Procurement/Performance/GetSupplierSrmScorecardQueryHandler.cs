// <copyright file="GetSupplierSrmScorecardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Rates a supplier (Laravel "SrmController::supplierScorecard").
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="calculator">The rating calculator.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetSupplierSrmScorecardQueryHandler(SupplierAccess access, SupplierRatingCalculator calculator, ITenantCalendar calendar)
    : IRequestHandler<GetSupplierSrmScorecardQuery, SrmSupplierRatingDto>
{
    /// <inheritdoc />
    public Task<SrmSupplierRatingDto> Handle(GetSupplierSrmScorecardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SrmSupplierRatingDto> HandleCoreAsync(GetSupplierSrmScorecardQuery request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var period = ProcurementPeriod.Resolve(request.Input, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        return await calculator.RateAsync(supplier, period, cancellationToken).ConfigureAwait(false);
    }
}
