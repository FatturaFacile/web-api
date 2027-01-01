// <copyright file="NotifyConsignmentDeadlinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="NotifyConsignmentDeadlinesCommand"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="clock">The clock.</param>
public sealed class NotifyConsignmentDeadlinesCommandHandler(
    IRepository<ConsignmentLotPosition> lots,
    IRepository<ConsignmentAgreement> agreements,
    ConsignmentDeadlineNotifier notifier,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
    : IRequestHandler<NotifyConsignmentDeadlinesCommand, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(NotifyConsignmentDeadlinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? StageOf(int days, ConsignmentLotPosition lot)
    {
        if (days <= ConsignmentRules.RedDays)
        {
            if (lot.Notified7At is not null)
            {
                return null;
            }

            return days <= 0 ? "EXPIRED" : "DAYS_7";
        }

        return days <= ConsignmentRules.AmberDays && lot.Notified30At is null ? "DAYS_30" : null;
    }

    private async Task<IReadOnlyList<Guid>> HandleCoreAsync(NotifyConsignmentDeadlinesCommand request, CancellationToken cancellationToken)
    {
        string[] statuses = [.. ConsignmentVocabulary.OpenLotStatuses];
        var open = (await lots.ListAsync(l => statuses.Contains(l.Status), cancellationToken).ConfigureAwait(false))
            .Where(l => l.RemainingQuantity > 0m)
            .OrderBy(l => l.DeadlineDate)
            .ToList();
        var owners = (await agreements.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var toInvoice = new HashSet<Guid>();
        foreach (var lot in open)
        {
            if (!owners.TryGetValue(lot.AgreementId, out var agreement))
            {
                continue;
            }

            var days = ConsignmentRules.DaysRemaining(today, lot.DeadlineDate);
            if (days <= 0 && (ConsignmentRules.ExpiryInvoiceIsMandatory(agreement.FiscalJurisdiction) || agreement.AutoInvoiceOnExpiry))
            {
                _ = toInvoice.Add(agreement.Id);
                continue;
            }

            var stage = StageOf(days, lot);
            if (stage is null)
            {
                continue;
            }

            await notifier.NotifyAsync(stage, agreement, lot, days, autoInvoiced: false, cancellationToken).ConfigureAwait(false);
            lot.Notified30At ??= clock.UtcNow;
            if (days <= ConsignmentRules.RedDays)
            {
                lot.Notified7At = clock.UtcNow;
            }

            lots.Update(lot);
        }

        return [.. toInvoice];
    }
}
