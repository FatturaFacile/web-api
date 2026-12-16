// <copyright file="GetDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>
/// Handles <see cref="GetDashboardQuery"/>: the overdue positions per currency and jurisdiction, what the proposal would send now, the
/// notices of the last 30 days, the open enforcement dossiers and the PEC notices still waiting for their delivery receipt.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="contacts">The customers.</param>
/// <param name="notices">The notices.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="batches">The batches.</param>
/// <param name="builder">The proposal builder.</param>
/// <param name="jurisdictions">The jurisdiction resolver.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetDashboardQueryHandler(
    IRepository<ReceivableOpenItem> items,
    IRepository<Contact> contacts,
    IRepository<DunningNotice> notices,
    IRepository<DunningDossier> dossiers,
    IRepository<DunningBatch> batches,
    ProposalBuilder builder,
    DebtJurisdictionResolver jurisdictions,
    ITenantCalendar calendar)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private const int RecentDays = 30;

    /// <inheritdoc/>
    public Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsSent(DunningNotice notice) =>
        string.Equals(notice.Status, DunningNoticeStatuses.Sent, StringComparison.Ordinal) || string.Equals(notice.Status, DunningNoticeStatuses.Delivered, StringComparison.Ordinal);

    private static bool Is(DunningNotice notice, string status) => string.Equals(notice.Status, status, StringComparison.Ordinal);

    private async Task<IReadOnlyList<DashboardOverdueDto>> OverdueAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var companyCountry = await jurisdictions.CompanyCountryAsync(cancellationToken).ConfigureAwait(false);
        var statuses = new[] { ReceivableStatus.Open, ReceivableStatus.PartiallyPaid, ReceivableStatus.Disputed }.Select(s => s.ToWire()).ToList();
        var overdue = await items
            .ListAsync(i => statuses.Contains(i.Status) && i.OpenAmount > 0m && i.DocumentType != ProposalDataLoader.ChargeDocumentType && i.DueDate < asOf, cancellationToken)
            .ConfigureAwait(false);
        var customerIds = overdue.Select(i => i.CustomerId).Distinct().ToList();
        var found = await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var known = found.ToDictionary(c => c.Id);
        string JurisdictionOf(ReceivableOpenItem item) =>
            known.TryGetValue(item.CustomerId, out var contact) ? DebtJurisdictionResolver.Of(contact.Country, companyCountry) : DebtJurisdictions.Italy;
        var groups = overdue.GroupBy(i => (i.Currency, Jurisdiction: JurisdictionOf(i)));
        var rows = groups.Select(g => new DashboardOverdueDto(g.Key.Currency, g.Key.Jurisdiction, InterestCalculator.Round2(g.Sum(i => i.OpenAmount)), g.Count()));
        return [.. rows.OrderBy(o => o.Currency, StringComparer.Ordinal).ThenBy(o => o.Jurisdiction, StringComparer.Ordinal)];
    }

    private async Task<DashboardDto> HandleCoreAsync(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var asOf = DebtFilterRules.DayOf(request.AsOf.Value) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var proposal = await builder.BuildAsync(new ProposalFilters { IncludeExcluded = true }, asOf, cancellationToken).ConfigureAwait(false);
        var byLevel = DebtCollectionLookups.Levels.ToDictionary(l => l.ToString(CultureInfo.InvariantCulture), _ => 0, StringComparer.Ordinal);
        var interest = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        var excluded = 0;
        foreach (var row in proposal.Items)
        {
            if (string.Equals(row.Status, ProposalItemDto.Proposed, StringComparison.Ordinal))
            {
                byLevel[(row.ProposedLevel ?? 0).ToString(CultureInfo.InvariantCulture)]++;
                interest[row.Currency] = interest.GetValueOrDefault(row.Currency) + row.InterestAmount;
            }
            else if (string.Equals(row.Status, ProposalItemDto.Excluded, StringComparison.Ordinal))
            {
                excluded++;
            }
        }

        var since = asOf.AddDays(-RecentDays).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var recent = await notices.ListAsync(n => n.CreatedAt >= since && n.Status != DunningNoticeStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        return new DashboardDto
        {
            Overdue = await OverdueAsync(asOf, cancellationToken).ConfigureAwait(false),
            Proposals = new DashboardProposalsDto(byLevel.Values.Sum(), byLevel),
            Excluded = excluded,
            Notices30d = new DashboardNoticesDto(
                recent.Count(IsSent),
                recent.Count(n => Is(n, DunningNoticeStatuses.Failed)),
                recent.Count(n => Is(n, DunningNoticeStatuses.Delivered))),
            EnforcementOpen = await dossiers.CountAsync(d => d.Status == DunningDossierStatuses.Generated || d.Status == DunningDossierStatuses.Submitted, cancellationToken).ConfigureAwait(false),
            PecAwaitingReceipts = await notices.CountAsync(n => n.Channel == DunningChannels.Pec && n.Status == DunningNoticeStatuses.Sent, cancellationToken).ConfigureAwait(false),
            InterestAccrued = [.. interest.Select(p => new DashboardAmountDto(p.Key, InterestCalculator.Round2(p.Value)))],
            BatchesRunning = await batches.CountAsync(b => b.Status == DunningBatchStatuses.Pending || b.Status == DunningBatchStatuses.Processing, cancellationToken).ConfigureAwait(false),
        };
    }
}
