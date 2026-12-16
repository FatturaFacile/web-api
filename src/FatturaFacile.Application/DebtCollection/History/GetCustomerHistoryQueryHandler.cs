// <copyright file="GetCustomerHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dashboard;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>
/// Handles <see cref="GetCustomerHistoryQuery"/>: the overdue balance, the interest and fees charged, the notices with their PEC receipts,
/// the enforcement dossiers, the exclusions, the payment plans and the chronological timeline (Laravel "CustomerHistoryService").
/// </summary>
/// <param name="contacts">The customers.</param>
/// <param name="items">The open items.</param>
/// <param name="notices">The notices.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="exclusions">The exclusions.</param>
/// <param name="plans">The payment plans.</param>
/// <param name="events">The events.</param>
/// <param name="executor">The query executor.</param>
/// <param name="noticeReader">The notice reader.</param>
/// <param name="dossierReader">The dossier reader.</param>
/// <param name="exclusionReader">The exclusion reader.</param>
/// <param name="planReader">The payment plan reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetCustomerHistoryQueryHandler(
    IRepository<Contact> contacts,
    IRepository<ReceivableOpenItem> items,
    IRepository<DunningNotice> notices,
    IRepository<DunningDossier> dossiers,
    IRepository<DunningExclusion> exclusions,
    IRepository<DunningPaymentPlan> plans,
    IRepository<DunningEvent> events,
    IQueryExecutor executor,
    NoticeReader noticeReader,
    DunningDossierReader dossierReader,
    ExclusionReader exclusionReader,
    PaymentPlanReader planReader,
    ITenantCalendar calendar)
    : IRequestHandler<GetCustomerHistoryQuery, CustomerHistoryDto>
{
    private const int TimelineLimit = 200;

    /// <inheritdoc/>
    public Task<CustomerHistoryDto> Handle(GetCustomerHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyDictionary<string, JsonElement> PayloadOf(string? json)
    {
        var empty = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
        {
            return empty;
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? empty;
        }
        catch (JsonException)
        {
            return empty;
        }
    }

    private static IReadOnlyList<DashboardAmountDto> Amounts(IEnumerable<(string Currency, decimal Amount)> values)
    {
        var totals = values
            .GroupBy(v => v.Currency, StringComparer.Ordinal)
            .Select(g => new DashboardAmountDto(g.Key, InterestCalculator.Round2(g.Sum(v => v.Amount))));
        return [.. totals.OrderBy(a => a.Currency, StringComparer.Ordinal)];
    }

    private static DunningEventDto ToEvent(DunningEvent row) => new()
    {
        Id = row.Id,
        Event = row.Event,
        OccurredAt = row.OccurredAt,
        Level = row.Level,
        Amount = row.Amount,
        Currency = row.Currency,
        SubjectType = row.SubjectType,
        SubjectId = row.SubjectId,
        Payload = PayloadOf(row.Payload),
        ActorId = row.ActorId,
    };

    private static bool IsLive(DunningNotice notice) => !string.Equals(notice.Status, DunningNoticeStatuses.Cancelled, StringComparison.Ordinal);

    private async Task<HistorySummaryDto> SummaryAsync(Guid customerId, DateOnly today, IReadOnlyList<DunningNotice> own, IReadOnlyList<DunningExclusion> ownExclusions, IReadOnlyList<DunningPaymentPlan> ownPlans, CancellationToken cancellationToken)
    {
        var settled = new[] { ReceivableStatus.Paid, ReceivableStatus.WrittenOff }.Select(s => s.ToWire()).ToList();
        var overdue = await items
            .ListAsync(i => i.CustomerId == customerId && i.OpenAmount > 0m && i.DueDate < today && !settled.Contains(i.Status), cancellationToken)
            .ConfigureAwait(false);
        var live = own.Where(IsLive).ToList();
        return new HistorySummaryDto(
            OpenOverdue: Amounts(overdue.Select(i => (i.Currency, i.OpenAmount))),
            CurrentLevel: live.Count == 0 ? null : live.Max(n => n.Level),
            InterestAccrued: Amounts(live.Select(n => (n.Currency, n.Interest))),
            FeesCharged: Amounts(live.Select(n => (n.Currency, n.Fee))),
            ActiveExclusions: ownExclusions.Count(e => e.ReleasedAt is null),
            ActivePlans: ownPlans.Count(p => string.Equals(p.Status, DunningPlanStatuses.Active, StringComparison.Ordinal)));
    }

    private async Task<CustomerHistoryDto> HandleCoreAsync(GetCustomerHistoryQuery request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId;
        var customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.CustomerNotFound();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var found = await notices.ListAsync(n => n.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        var own = found.OrderByDescending(n => n.IssuedOn).ThenByDescending(n => n.Number, StringComparer.Ordinal).ToList();
        var ownDossiers = (await dossiers.ListAsync(d => d.CustomerId == customerId, cancellationToken).ConfigureAwait(false)).OrderByDescending(d => d.GeneratedAt).ToList();
        var ownExclusions = (await exclusions.ListAsync(e => e.CustomerId == customerId, cancellationToken).ConfigureAwait(false)).OrderByDescending(e => e.CreatedAt).ToList();
        var ownPlans = (await plans.ListAsync(p => p.CustomerId == customerId, cancellationToken).ConfigureAwait(false)).OrderByDescending(p => p.CreatedAt).ToList();
        var timeline = await executor
            .ToListAsync(events.Query().Where(e => e.CustomerId == customerId).OrderByDescending(e => e.OccurredAt).Take(TimelineLimit), cancellationToken)
            .ConfigureAwait(false);
        return new CustomerHistoryDto
        {
            Customer = new HistoryCustomerDto(customer.Id, CustomerNames.Of(customer), customer.Country, customer.Pec, customer.Email),
            Summary = await SummaryAsync(customerId, today, own, ownExclusions, ownPlans, cancellationToken).ConfigureAwait(false),
            Notices = await noticeReader.PresentAsync(own, cancellationToken).ConfigureAwait(false),
            Dossiers = await dossierReader.PresentAsync(ownDossiers, cancellationToken).ConfigureAwait(false),
            Exclusions = await exclusionReader.PresentAsync(ownExclusions, cancellationToken).ConfigureAwait(false),
            Plans = await planReader.PresentAsync(ownPlans, cancellationToken).ConfigureAwait(false),
            Timeline = [.. timeline.Select(ToEvent)],
        };
    }
}
