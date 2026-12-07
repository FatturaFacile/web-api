// <copyright file="GetVatAnnualReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="GetVatAnnualReconciliationQuery"/>: needs accounting access (Laravel policy "viewAny").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The reconciliation service.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetVatAnnualReconciliationQueryHandler(LedgerAccountingAccess access, VatAnnualReconciliationService service, ITenantCalendar calendar)
    : IRequestHandler<GetVatAnnualReconciliationQuery, VatAnnualReconciliationDto>
{
    /// <inheritdoc/>
    public Task<VatAnnualReconciliationDto> Handle(GetVatAnnualReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatAnnualReconciliationDto> HandleCoreAsync(GetVatAnnualReconciliationQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year ?? (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).Year;
        return await service.ReconcileAsync(year, cancellationToken).ConfigureAwait(false);
    }
}
