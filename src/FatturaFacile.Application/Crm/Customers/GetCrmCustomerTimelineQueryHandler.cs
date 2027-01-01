// <copyright file="GetCrmCustomerTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>Handles <see cref="GetCrmCustomerTimelineQuery"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="activities">The activities.</param>
/// <param name="deals">The deals.</param>
/// <param name="leads">The leads.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="translator">The translator.</param>
public sealed class GetCrmCustomerTimelineQueryHandler(
    IRepository<CrmAccount> accounts,
    IRepository<CrmActivity> activities,
    IRepository<CrmOpportunity> deals,
    IRepository<CrmLead> leads,
    IRepository<Invoice> invoices,
    IRepository<PortalTicket> tickets,
    IRepository<RecurringContract> contracts,
    ITranslator translator)
    : IRequestHandler<GetCrmCustomerTimelineQuery, IReadOnlyList<CrmTimelineEventDto>>
{
    private const int PerSource = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmTimelineEventDto>> Handle(GetCrmCustomerTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime Midnight(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    private async Task<IReadOnlyList<CrmTimelineEventDto>> HandleCoreAsync(GetCrmCustomerTimelineQuery request, CancellationToken cancellationToken)
    {
        var id = request.AccountId;
        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), id);
        bool Wanted(string type) => request.Types.Count == 0 || request.Types.Contains(type, StringComparer.Ordinal);
        var events = new List<CrmTimelineEventDto>();
        var ownDeals = await deals.ListAsync(d => d.AccountId == id, cancellationToken).ConfigureAwait(false);
        var contactId = account.ContactId;
        if (Wanted("opportunity"))
        {
            events.AddRange(ownDeals.OrderByDescending(d => d.CreatedAt).Take(PerSource).Select(d => new CrmTimelineEventDto(
                "opportunity", d.Id, d.CreatedAt ?? default, d.Name, d.Status, CrmText.Money(d.Amount), d.OpportunityNumber, string.Empty)));
        }

        if (Wanted("activity"))
        {
            List<Guid?> related = [id, .. ownDeals.Select(d => (Guid?)d.Id)];
            if (contactId is not null)
            {
                related.Add(contactId);
            }

            // Identifiers are unique across accounts, contacts and opportunities, so the id alone selects the activities.
            var found = await activities.ListAsync(a => related.Contains(a.RelatedId), cancellationToken).ConfigureAwait(false);
            events.AddRange(found.OrderByDescending(a => a.CreatedAt).Take(PerSource).Select(a => new CrmTimelineEventDto(
                "activity", a.Id, a.CompletedAt ?? a.DueDate ?? a.CreatedAt ?? default, a.Subject, a.Status, Amount: null, Reference: null, string.Empty)));
        }

        if (Wanted("lead"))
        {
            var accountKey = (Guid?)id;
            var found = await leads.ListAsync(l => l.ConvertedAccountId == accountKey, cancellationToken).ConfigureAwait(false);
            events.AddRange(found.Take(PerSource).Select(l => new CrmTimelineEventDto(
                "lead", l.Id, l.CreatedAt ?? default, l.CompanyName ?? $"{l.FirstName} {l.LastName}".Trim(), l.Status, Amount: null, Reference: null, string.Empty)));
        }

        if (contactId is { } contact)
        {
            if (Wanted("invoice"))
            {
                var found = await invoices.ListAsync(i => i.ContactId == contact, cancellationToken).ConfigureAwait(false);
                events.AddRange(found.OrderByDescending(i => i.Date).Take(PerSource).Select(i => new CrmTimelineEventDto(
                    "invoice", i.Id, Midnight(i.Date), i.InvoiceNumber, i.Status, CrmText.Money(i.TotalGross), i.InvoiceNumber, string.Empty)));
            }

            if (Wanted("ticket"))
            {
                var found = await tickets.ListAsync(t => t.ContactId == contact, cancellationToken).ConfigureAwait(false);
                events.AddRange(found.OrderByDescending(t => t.CreatedAt).Take(PerSource).Select(t => new CrmTimelineEventDto(
                    "ticket", t.Id, t.CreatedAt ?? default, t.Subject, t.Status, Amount: null, t.TicketNumber, string.Empty)));
            }

            if (Wanted("contract"))
            {
                var found = await contracts.ListAsync(c => c.CustomerId == contact, cancellationToken).ConfigureAwait(false);
                events.AddRange(found.OrderByDescending(c => c.StartDate).Take(PerSource).Select(c => new CrmTimelineEventDto(
                    "contract", c.Id, Midnight(c.StartDate), c.Title, c.Status, Amount: null, c.ContractNumber, string.Empty)));
            }
        }

        var from = request.From is { } first ? Midnight(first) : (DateTime?)null;
        var to = request.To is { } last ? Midnight(last.AddDays(1)) : (DateTime?)null;
        var page = events
            .Where(e => (from is null || e.OccurredAt >= from) && (to is null || e.OccurredAt < to))
            .OrderByDescending(e => e.OccurredAt)
            .Take(request.Limit ?? 50)
            .ToList();
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var type in page.Select(e => e.Type).Distinct(StringComparer.Ordinal))
        {
            labels[type] = await translator.TranslateAsync("crm.timeline." + type, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? type;
        }

        return [.. page.Select(e => e with { Label = labels[e.Type] })];
    }
}
