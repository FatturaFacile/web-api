// <copyright file="CommissionAccruer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Creates the ledger entries of an issued invoice (Laravel "CommissionAccrualService::accrue"): one entry per invoice line and
/// agent, plus one for the parent agent of a sub-agent, with the rule and the rate of that moment frozen on the entry. A line that
/// already has its entry is skipped, so accruing twice creates nothing new.
/// </summary>
/// <param name="agents">The agents of the sale.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="entries">The ledger entries.</param>
/// <param name="planner">The planner of the commission of the lines.</param>
/// <param name="zones">The zone resolver.</param>
/// <param name="categories">The product categories.</param>
/// <param name="currency">The accounting currency of the tenant.</param>
public sealed class CommissionAccruer(
    CommissionAgentDirectory agents,
    IRepository<InvoiceItem> items,
    IRepository<CommissionEntry> entries,
    CommissionLinePlanner planner,
    ZoneResolver zones,
    IProductCategoryLookup categories,
    AccountingCurrency currency)
{
    /// <summary>Accrues the commissions of an issued, counted invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries just created and tracked; the caller saves them.</returns>
    public Task<IReadOnlyList<CommissionEntry>> AccrueAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return AccrueCoreAsync(invoice, cancellationToken);
    }

    private static bool ContractCovers(AgentProfile profile, DateOnly on) =>
        (profile.ContractStart is null || on >= profile.ContractStart) && (profile.ContractEnd is null || on <= profile.ContractEnd);

    private static CommissionEntry NewEntry(
        Invoice invoice,
        AgentProfile agent,
        PlannedCommissionLine line,
        string role,
        string basis,
        decimal? rate,
        decimal commission)
    {
        var entry = new CommissionEntry(agent.Id, role, invoice.Id, line.Item.Id, basis, invoice.Currency, invoice.Date)
        {
            Rate = rate,
            RuleId = line.Rule?.Id,
        };
        entry.SetAmounts(line.Base, commission);
        return entry;
    }

    private async Task<IReadOnlyList<CommissionEntry>> AccrueCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var representative = await agents.RepresentativeOfAsync(invoice, cancellationToken).ConfigureAwait(false);
        var profile = representative is null ? null : await agents.ActiveProfileOfAsync(representative, cancellationToken).ConfigureAwait(false);
        if (representative is null || profile is null || !ContractCovers(profile, invoice.Date))
        {
            return [];
        }

        // Statements are in the accounting currency, like the legacy commission accrual.
        if (!string.Equals(invoice.Currency, await currency.CodeAsync(cancellationToken).ConfigureAwait(false), StringComparison.Ordinal))
        {
            return [];
        }

        var invoiceId = invoice.Id;
        var lines = (await items.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Id.ToString(), StringComparer.Ordinal)
            .ToList();
        if (lines.Count == 0)
        {
            return [];
        }

        var accrued = (await entries.ListAsync(e => e.InvoiceId == invoiceId && e.Role == EntryRoles.Primary, cancellationToken).ConfigureAwait(false))
            .Select(e => e.InvoiceItemId)
            .ToHashSet();
        var productIds = lines.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var context = new AccrualContext(
            invoice,
            profile,
            lines,
            accrued,
            await categories.CategoriesOfAsync(productIds, cancellationToken).ConfigureAwait(false),
            await zones.ZoneIdsForAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false),
            profile.DefaultRate ?? representative.DefaultCommissionRate);
        var planned = await planner.PlanAsync(context, cancellationToken).ConfigureAwait(false);
        var parent = await agents.ActiveParentOfAsync(profile, cancellationToken).ConfigureAwait(false);
        var created = new List<CommissionEntry>();
        foreach (var line in planned)
        {
            await CreateEntriesAsync(invoice, profile, parent, line, created, cancellationToken).ConfigureAwait(false);
        }

        return created;
    }

    private async Task CreateEntriesAsync(
        Invoice invoice,
        AgentProfile profile,
        AgentProfile? parent,
        PlannedCommissionLine line,
        List<CommissionEntry> created,
        CancellationToken cancellationToken)
    {
        var basis = line.Rule?.AccrualBasis ?? profile.AccrualBasis;
        var commission = line.Commission;
        var overrideAmount = 0m;
        decimal? overrideRate = null;
        if (parent is not null)
        {
            var value = profile.ParentSplitValue ?? 0m;
            overrideRate = CommissionMath.Round(value, CommissionMath.RateScale);
            var split = ParentSplit.Of(profile.ParentSplitMode, value, commission, line.Base);
            commission = split.Primary;
            overrideAmount = split.Override;
        }

        var primary = NewEntry(invoice, profile, line, EntryRoles.Primary, basis, line.Rate, commission);
        await entries.AddAsync(primary, cancellationToken).ConfigureAwait(false);
        created.Add(primary);
        if (parent is not null && overrideAmount != 0m)
        {
            var secondary = NewEntry(invoice, parent, line, EntryRoles.ParentOverride, basis, overrideRate, overrideAmount);
            secondary.SourceEntryId = primary.Id;
            await entries.AddAsync(secondary, cancellationToken).ConfigureAwait(false);
            created.Add(secondary);
        }
    }
}
