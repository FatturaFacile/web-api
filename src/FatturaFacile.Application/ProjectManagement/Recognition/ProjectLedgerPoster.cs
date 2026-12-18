// <copyright file="ProjectLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>
/// Books the ledger entries of the revenue of a project (Laravel: the consumers of the recognition, closure and provision events of
/// the General Ledger): the change of the contract asset against revenue (signed), the cost of revenue released from work in progress
/// (signed) and the provision of the expected loss. Each entry is booked once per source document.
/// </summary>
/// <param name="poster">The ledger poster.</param>
/// <param name="accounts">The ledger accounts.</param>
public sealed class ProjectLedgerPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts)
{
    /// <summary>The source of a revenue recognition entry.</summary>
    public const string RecognitionSource = "revenue_recognition";

    /// <summary>The source of the closure entry.</summary>
    public const string ClosureSource = "project_closure";

    /// <summary>The source of a provision entry.</summary>
    public const string ProvisionSource = "onerous_contract_provision";

    /// <summary>Finds the entry a source document booked.</summary>
    /// <param name="source">The source type.</param>
    /// <param name="sourceId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/>.</returns>
    public async Task<Guid?> EntryIdAsync(string source, Guid sourceId, CancellationToken cancellationToken) =>
        (await poster.FindAsync(source, sourceId, cancellationToken).ConfigureAwait(false))?.Id;

    /// <summary>Books the contract asset and cost of revenue movements of a recognition or of the closure.</summary>
    /// <param name="posting">The movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether an entry was booked (nothing moved, nothing is booked).</returns>
    public Task<bool> PostRevenueAsync(RevenuePosting posting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(posting);
        return PostRevenueCoreAsync(posting, cancellationToken);
    }

    /// <summary>Books the change of the provision of the expected loss of an onerous contract: an accrual when it grows, a release when it shrinks.</summary>
    /// <param name="runId">The valuation run.</param>
    /// <param name="projectId">The project.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="delta">The signed change of the provision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task PostProvisionAsync(Guid runId, Guid projectId, DateOnly date, decimal delta, CancellationToken cancellationToken)
    {
        var expense = await accounts.ByCodeAsync("6860", "Accantonamento per contratti onerosi (Onerous Contract Provision Expense)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var fund = await accounts.ByCodeAsync("2680", "Fondo contratti onerosi (Onerous Contracts Provision)", LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var description = delta > 0m ? "Provision for the expected loss of an onerous project contract" : "Release of the provision for an onerous project contract";
        _ = await poster.PostAsync(
            new SourcePosting(
                ProvisionSource,
                runId,
                date,
                description,
                [.. Pair(projectId, expense, fund, delta, "Onerous contract provision", "Onerous contracts fund")],
                EntryNumber: SourcePosting.NewEntryNumber("PRJ-ONER"),
                JournalType: JournalTypes.Adjusting),
            cancellationToken).ConfigureAwait(false);
    }

    private static JournalPostingLine[] Pair(Guid projectId, Guid first, Guid second, decimal signed, string firstText, string secondText)
    {
        var value = Math.Abs(signed);
        var increase = signed > 0m;
        return
        [
            new JournalPostingLine { AccountId = first, ProjectId = projectId, DebitAmount = increase ? value : 0m, CreditAmount = increase ? 0m : value, Description = firstText },
            new JournalPostingLine { AccountId = second, ProjectId = projectId, DebitAmount = increase ? 0m : value, CreditAmount = increase ? value : 0m, Description = secondText },
        ];
    }

    private async Task<bool> PostRevenueCoreAsync(RevenuePosting posting, CancellationToken cancellationToken)
    {
        if (posting.AssetChange == 0m && posting.CostRelease == 0m)
        {
            return false;
        }

        var lines = new List<JournalPostingLine>();
        if (posting.AssetChange != 0m)
        {
            var asset = await accounts.ByCodeAsync("1150", "Contract asset (Lavori da fatturare)", LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            var revenue = await accounts.ByCodeAsync("4000", "Contract revenue (Ricavi su commesse)", LedgerAccountTypes.Revenue, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
            lines.AddRange(Pair(posting.ProjectId, asset, revenue, posting.AssetChange, "Contract asset (recognised minus invoiced revenue)", "Contract revenue adjustment"));
        }

        if (posting.CostRelease != 0m)
        {
            var cost = await accounts.ByCodeAsync("5000", "Cost of Goods Sold (COGS)", LedgerAccountTypes.Cogs, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            var wip = await accounts.ByCodeAsync("1250", "Work in progress on contracts (Lavori in corso su ordinazione)", LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            lines.AddRange(Pair(posting.ProjectId, cost, wip, posting.CostRelease, "Cost of revenue released from WIP", "WIP relief"));
        }

        _ = await poster.PostAsync(
            new SourcePosting(posting.Source, posting.SourceId, posting.Date, posting.Description, lines, EntryNumber: SourcePosting.NewEntryNumber(posting.Prefix), JournalType: JournalTypes.Adjusting),
            cancellationToken).ConfigureAwait(false);
        return true;
    }
}
