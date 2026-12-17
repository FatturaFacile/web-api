// <copyright file="ManufacturingAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>The accounts of the manufacturing postings: the ones the company chose, else the module defaults.</summary>
/// <param name="settings">The chosen codes.</param>
/// <param name="accounts">The chart of accounts.</param>
public sealed class ManufacturingAccounts(IRepository<ManufacturingAccountSetting> settings, LedgerDefaultAccounts accounts)
{
    /// <summary>Raw materials.</summary>
    public const string RawMaterial = "raw_material";

    /// <summary>Work in progress.</summary>
    public const string Wip = "wip";

    /// <summary>Finished goods.</summary>
    public const string FinishedGoods = "finished_goods";

    /// <summary>Labor absorbed.</summary>
    public const string LaborAbsorbed = "labor_absorbed";

    /// <summary>Overhead absorbed.</summary>
    public const string OverheadAbsorbed = "overhead_absorbed";

    private static readonly Dictionary<string, (string Code, string Name, string Type, string Balance)> Defaults = new(StringComparer.Ordinal)
    {
        [RawMaterial] = ("1200", "Merchandise Inventory Asset", LedgerAccountTypes.Asset, NormalBalances.Debit),
        [Wip] = ("1210", "Work in progress (production)", LedgerAccountTypes.Asset, NormalBalances.Debit),
        [FinishedGoods] = ("1200", "Merchandise Inventory Asset", LedgerAccountTypes.Asset, NormalBalances.Debit),
        [LaborAbsorbed] = ("5810", "Production labour absorbed", LedgerAccountTypes.Expense, NormalBalances.Credit),
        [OverheadAbsorbed] = ("5820", "Production overhead absorbed", LedgerAccountTypes.Expense, NormalBalances.Credit),
        ["subcontract_accrual"] = ("2010", "GR/IR Clearing Account", LedgerAccountTypes.Liability, NormalBalances.Credit),
        ["material_variance"] = ("5910", "Production material variance", LedgerAccountTypes.Expense, NormalBalances.Debit),
        ["labor_variance"] = ("5920", "Production labour variance", LedgerAccountTypes.Expense, NormalBalances.Debit),
        ["overhead_variance"] = ("5930", "Production overhead variance", LedgerAccountTypes.Expense, NormalBalances.Debit),
        ["subcontract_variance"] = ("5940", "Production subcontracting variance", LedgerAccountTypes.Expense, NormalBalances.Debit),
    };

    /// <summary>Gets the roles a company can configure.</summary>
    public static IReadOnlyCollection<string> Roles => Defaults.Keys;

    /// <summary>Resolves the account of a role, creating it when the chart lacks it.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    public async Task<Guid> IdAsync(string role, CancellationToken cancellationToken)
    {
        var fallback = Defaults[role];
        var chosen = await settings.ListAsync(s => s.Role == role, cancellationToken).ConfigureAwait(false);
        var code = chosen.Count > 0 ? chosen[0].AccountCode : fallback.Code;
        return await accounts.ByCodeAsync(code, fallback.Name, fallback.Type, fallback.Balance, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the codes in force.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public async Task<AccountingSettingsDto> ReadAsync(CancellationToken cancellationToken)
    {
        var chosen = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => s.Role, s => s.AccountCode, StringComparer.Ordinal);
        string Code(string role) => chosen.GetValueOrDefault(role) ?? Defaults[role].Code;
        return new(
            Code(RawMaterial),
            Code(Wip),
            Code(FinishedGoods),
            Code(LaborAbsorbed),
            Code(OverheadAbsorbed),
            Code("subcontract_accrual"),
            Code("material_variance"),
            Code("labor_variance"),
            Code("overhead_variance"),
            Code("subcontract_variance"));
    }
}
