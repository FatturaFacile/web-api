// <copyright file="InvoiceExpiredConsignmentLotsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="InvoiceExpiredConsignmentLotsCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="poster">The poster.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="calendar">The calendar.</param>
public sealed class InvoiceExpiredConsignmentLotsCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsignmentLedger ledger,
    ConsumptionPoster poster,
    ConsignmentDeadlineNotifier notifier,
    ITenantCalendar calendar)
    : IRequestHandler<InvoiceExpiredConsignmentLotsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(InvoiceExpiredConsignmentLotsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(InvoiceExpiredConsignmentLotsCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var expired = (await ledger.OpenLotsAsync(agreement.Id, productId: null, cancellationToken).ConfigureAwait(false))
            .Where(l => l.DeadlineDate <= today)
            .ToList();
        if (expired.Count == 0
            || !(ConsignmentRules.ExpiryInvoiceIsMandatory(agreement.FiscalJurisdiction) || agreement.AutoInvoiceOnExpiry))
        {
            return 0;
        }

        var allocations = expired.ConvertAll(l => new LotAllocation(
            l.Id,
            l.ProductId,
            l.RemainingQuantity,
            l.UnitPrice,
            l.TaxRate,
            l.SourceDdtNumber,
            l.SourceDdtDate,
            l.BatchOrSerialNumber));
        _ = await poster.PostAsync(agreement, allocations, ConsignmentVocabulary.ExpiryAutoInvoice, today, notes: null, userId: null, cancellationToken).ConfigureAwait(false);
        foreach (var lot in expired)
        {
            await notifier.NotifyAsync("EXPIRED", agreement, lot, daysRemaining: 0, autoInvoiced: true, cancellationToken).ConfigureAwait(false);
        }

        return expired.Count;
    }
}
