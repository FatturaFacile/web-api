// <copyright file="LandedCostJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Books a landed cost (Laravel "ProcurementLedgerService::postLandedCost"): merchandise inventory is debited and the landed cost
/// clearing account of the procurement settings, cleared later by the invoice of the carrier or customs broker, is credited, in
/// the currency of the cost and dated its date. A missing or locked fiscal period refuses the landed cost with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts, created on first use.</param>
/// <param name="settings">The procurement settings.</param>
public sealed class LandedCostJournalPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts, ProcurementSettingsService settings) : ILandedCostJournalPoster
{
    private const string ClearingAccountName = "Landed costs clearing";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cost);
        return PostCoreAsync(cost, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        if (cost.Amount <= 0m)
        {
            return null;
        }

        var code = (await settings.ForTenantAsync(cancellationToken).ConfigureAwait(false)).LandedCostClearingAccountCode;
        var inventory = await accounts.InventoryAsync(cancellationToken).ConfigureAwait(false);
        var clearing = await accounts.LiabilityAsync(code, ClearingAccountName, cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            new() { AccountId = inventory, DebitAmount = cost.Amount, Currency = cost.Currency, Description = "Landed cost capitalized into inventory" },
            new() { AccountId = clearing, CreditAmount = cost.Amount, Currency = cost.Currency, Description = "Landed cost to be invoiced" },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.LandedCostSource,
                cost.Id,
                cost.CostDate,
                $"Landed cost {cost.LandedCostNumber}",
                lines,
                cost.LandedCostNumber,
                cost.LandedCostNumber),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
