// <copyright file="AccrueCommissionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="AccrueCommissionsCommand"/> (Laravel "SalesCommissionService::accrue"): one commission per issued
/// invoice of the period that carries an agent, with the rate of the agent at that moment and a negative base for a credit
/// note. An invoice accrues once, so a second run creates nothing. Invoices in a currency other than the accounting one are
/// left out and counted, because a statement is posted in the accounting currency.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="invoiceReader">The invoice reader of the commissions.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="commissions">The commission repository.</param>
/// <param name="settings">The receivables settings, for the accounting currency.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AccrueCommissionsCommandHandler(
    CommissionAccessGuard guard,
    CommissionInvoices invoiceReader,
    IRepository<SalesRepresentative> representatives,
    IRepository<SalesCommission> commissions,
    ReceivablesSettings settings,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AccrueCommissionsCommand, CommissionAccrualDto>
{
    /// <inheritdoc/>
    public Task<CommissionAccrualDto> Handle(AccrueCommissionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionAccrualDto> HandleCoreAsync(AccrueCommissionsCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var currency = (await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
        var issued = await invoiceReader.IssuedAsync(command.From.Value!.Value, command.To.Value!.Value, currency: null, cancellationToken).ConfigureAwait(false);
        var agents = await invoiceReader.AgentsOfAsync(issued, cancellationToken).ConfigureAwait(false);
        var byId = (await representatives.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var invoiceIds = issued.Select(i => (Guid?)i.Id).ToList();
        var existing = invoiceIds.Count == 0
            ? []
            : (await commissions.ListAsync(c => invoiceIds.Contains(c.InvoiceId), cancellationToken).ConfigureAwait(false)).Select(c => c.InvoiceId).ToHashSet();
        var accrued = 0;
        var skipped = 0;
        foreach (var invoice in issued)
        {
            if (!agents.TryGetValue(invoice.Id, out var agentId) || !byId.TryGetValue(agentId, out var representative) || existing.Contains(invoice.Id))
            {
                continue;
            }

            if (!string.Equals(invoice.Currency, currency, StringComparison.Ordinal))
            {
                skipped++;
                continue;
            }

            var commission = new SalesCommission(representative.Id, invoice.Id, CommissionInvoices.SignedNet(invoice), representative.DefaultCommissionRate);
            commission.AssignTenant(tenants.TenantId);
            await commissions.AddAsync(commission, cancellationToken).ConfigureAwait(false);
            accrued++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CommissionAccrualDto(accrued, skipped);
    }
}
