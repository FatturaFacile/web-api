// <copyright file="StatementComputer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Works out what a statement of an agent for a period contains (Laravel "StatementService::compute"). A statement sweeps every
/// ledger entry whose eligible amount, as of the end of the period, is not settled yet. Because the eligible amount of a cash-basis
/// commission only grows with bank-reconciled collections, a commission that waits for the bank can never reach a statement.
/// </summary>
/// <param name="statements">The statements.</param>
/// <param name="entries">The ledger entries.</param>
/// <param name="movements">The ledger movements.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="engine">The fiscal engine.</param>
public sealed class StatementComputer(
    IRepository<Statement> statements,
    IRepository<CommissionEntry> entries,
    IRepository<EntryMovement> movements,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    AgentFiscalEngine engine)
{
    private const string DefaultCurrency = "EUR";

    private const int EligibleScale = 4;

    /// <summary>Works out the statement of a period.</summary>
    /// <param name="profile">The agent.</param>
    /// <param name="start">The first day of the period.</param>
    /// <param name="end">The last day of the period.</param>
    /// <param name="balance">The yearly balance before the statement; a blank one for a preview.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the summary.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The period is not valid or a fiscal parameter is missing.</exception>
    public Task<StatementComputation> ComputeAsync(AgentProfile profile, DateOnly start, DateOnly end, AgentYearBalance? balance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return ComputeCoreAsync(profile, start, end, balance, cancellationToken);
    }

    private async Task<StatementComputation> ComputeCoreAsync(AgentProfile profile, DateOnly start, DateOnly end, AgentYearBalance? balance, CancellationToken cancellationToken)
    {
        if (end < start)
        {
            throw StatementErrors.EndBeforeStart();
        }

        if (start.Year != end.Year)
        {
            throw StatementErrors.SpansYears();
        }

        var drawn = await statements
            .ListAsync(s => s.AgentProfileId == profile.Id && s.Status != StatementStatuses.Void, cancellationToken)
            .ConfigureAwait(false);
        if (drawn.Count > 0 && start <= drawn.Max(s => s.PeriodEnd))
        {
            throw StatementErrors.Overlap();
        }

        var basis = balance ?? new AgentYearBalance(profile.Id, end.Year);
        var lines = await LinesAsync(profile, end, cancellationToken).ConfigureAwait(false);
        var own = lines.Where(l => string.Equals(l.Role, EntryRoles.Primary, StringComparison.Ordinal)).Sum(l => l.CommissionAmount);
        var overridden = lines.Where(l => string.Equals(l.Role, EntryRoles.ParentOverride, StringComparison.Ordinal)).Sum(l => l.CommissionAmount);
        var gross = CommissionMath.Round(own + overridden);
        var fiscal = await engine.SettleAsync(profile, end.Year, gross, basis, cancellationToken).ConfigureAwait(false);
        var summary = new StatementSummary(
            profile.Id,
            start,
            end,
            lines.Count == 0 ? DefaultCurrency : lines[0].Currency,
            lines.Count,
            CommissionMath.Round(lines.Where(l => string.Equals(l.Role, EntryRoles.Primary, StringComparison.Ordinal)).Sum(l => l.BaseAmount)),
            CommissionMath.Round(own),
            CommissionMath.Round(overridden),
            CommissionMath.Round(lines.Where(l => l.CommissionAmount < 0m).Sum(l => l.CommissionAmount)),
            gross,
            fiscal,
            fiscal.NetPayable(gross),
            await BlockedAmountAsync(profile, cancellationToken).ConfigureAwait(false));
        return new StatementComputation(lines, summary);
    }

    private async Task<IReadOnlyList<StatementDraftLine>> LinesAsync(AgentProfile profile, DateOnly end, CancellationToken cancellationToken)
    {
        var open = (await entries.ListAsync(e => e.AgentProfileId == profile.Id, cancellationToken).ConfigureAwait(false))
            .Where(e => e.EligibleAmount != e.SettledAmount)
            .ToList();
        if (open.Count == 0)
        {
            return [];
        }

        var entryIds = open.ConvertAll(e => e.Id);
        var invoiceIds = open.Select(e => e.InvoiceId).Distinct().ToList();
        var moved = await movements.ListAsync(m => entryIds.Contains(m.EntryId) && m.OccurredOn <= end, cancellationToken).ConfigureAwait(false);
        var eligibleAt = moved.GroupBy(m => m.EntryId).ToDictionary(g => g.Key, g => g.Sum(m => m.Amount));
        var invoiceById = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var contactIds = invoiceById.Values.Select(i => i.ContactId).Distinct().ToList();
        var contactById = contactIds.Count == 0
            ? []
            : (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var lines = new List<StatementDraftLine>();
        foreach (var entry in open)
        {
            var amount = CommissionMath.Round(Math.Round(eligibleAt.GetValueOrDefault(entry.Id), EligibleScale, MidpointRounding.AwayFromZero) - entry.SettledAmount);
            if (amount == 0m || entry.CommissionAmount == 0m)
            {
                continue;
            }

            _ = invoiceById.TryGetValue(entry.InvoiceId, out var invoice);
            string? customer = null;
            if (invoice is not null && contactById.TryGetValue(invoice.ContactId, out var contact))
            {
                customer = contact.DisplayName;
            }

            lines.Add(new StatementDraftLine(
                entry.Id,
                entry.InvoiceId,
                invoice?.InvoiceNumber,
                invoice?.Date,
                customer,
                entry.Role,
                entry.AccrualBasis,
                entry.Currency,
                CommissionMath.Round(entry.BaseAmount * amount / entry.CommissionAmount),
                entry.Rate,
                amount));
        }

        return
        [
            .. lines
                .OrderBy(l => l.InvoiceDate)
                .ThenBy(l => l.InvoiceNumber, StringComparer.Ordinal)
                .ThenBy(l => l.EntryId.ToString(), StringComparer.Ordinal),
        ];
    }

    private async Task<decimal> BlockedAmountAsync(AgentProfile profile, CancellationToken cancellationToken)
    {
        var waiting = EntryStatuses.Waiting;
        var pending = await entries
            .ListAsync(e => e.AgentProfileId == profile.Id && e.AccrualBasis == AccrualBases.Collected && waiting.Contains(e.Status), cancellationToken)
            .ConfigureAwait(false);
        return CommissionMath.Round(pending.Sum(e => Math.Max(0m, e.CommissionAmount - e.CreditedAmount - e.EligibleAmount)));
    }
}
