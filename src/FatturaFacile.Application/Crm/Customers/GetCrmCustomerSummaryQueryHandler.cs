// <copyright file="GetCrmCustomerSummaryQueryHandler.cs" company="Fattura Facile">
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

/// <summary>Handles <see cref="GetCrmCustomerSummaryQuery"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="profiles">The health profiles.</param>
/// <param name="deals">The deals.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCrmCustomerSummaryQueryHandler(
    IRepository<CrmAccount> accounts,
    IRepository<CrmAccountHealthProfile> profiles,
    IRepository<CrmOpportunity> deals,
    IRepository<Invoice> invoices,
    IRepository<PortalTicket> tickets,
    IRepository<RecurringContract> contracts,
    IDateTimeProvider clock)
    : IRequestHandler<GetCrmCustomerSummaryQuery, CrmCustomerSummaryDto>
{
    /// <inheritdoc/>
    public Task<CrmCustomerSummaryDto> Handle(GetCrmCustomerSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCustomerSummaryDto> HandleCoreAsync(GetCrmCustomerSummaryQuery request, CancellationToken cancellationToken)
    {
        var id = request.AccountId;
        var account = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), id);
        var profile = (await profiles.ListAsync(p => p.AccountId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var open = await deals.ListAsync(d => d.AccountId == id && d.Status == CrmOpportunityStatuses.Open, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var kpis = new CrmCustomerKpisDto
        {
            OpenPipelineValue = CrmText.Money(open.Sum(d => d.Amount)),
            OpenOpportunities = open.Count,
        };
        if (account.ContactId is { } contactId)
        {
            var issued = await invoices.ListAsync(
                i => i.ContactId == contactId && (i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted) && i.InvoiceType != InvoiceTypes.Proforma,
                cancellationToken).ConfigureAwait(false);
            var raised = await tickets.ListAsync(t => t.ContactId == contactId && t.Status != "closed" && t.Status != "resolved", cancellationToken).ConfigureAwait(false);
            var active = await contracts.ListAsync(c => c.CustomerId == contactId && c.Status == RecurringContractStatuses.Active, cancellationToken).ConfigureAwait(false);
            var soon = today.AddDays(60);
            kpis = kpis with
            {
                LifetimeValue = CrmText.Money(issued.Sum(i => string.Equals(i.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -Math.Abs(i.TotalGross) : i.TotalGross)),
                OverdueReceivableAmount = CrmText.Money(issued
                    .Where(i => !string.Equals(i.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) && i.DueDate < today)
                    .Sum(i => Math.Max(0m, i.TotalGross - i.TotalPaid))),
                OpenTickets = raised.Count,
                ActiveContracts = active.Count,
                ContractCoverage = active.Count == 0 ? "none" : "covered",
                ContractsExpiringSoon = active.Count(c => c.EndDate >= today && c.EndDate <= soon),
            };
        }

        return new CrmCustomerSummaryDto(
            new CrmCustomerAccountDto(account.Id, account.ContactId, account.Name, account.Tier, account.Status),
            new CrmCustomerHealthDto(
                profile?.HealthIndex ?? account.CustomerHealthIndex,
                profile?.ChurnRiskIndicator ?? account.ChurnRisk,
                profile?.LastInteractionAt ?? account.LastActivityAt),
            kpis);
    }
}
