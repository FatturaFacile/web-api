// <copyright file="AssetLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Posts the asset lifecycle to the general ledger (Laravel "AssetAccountingService"). The accounts come from the category of the asset
/// (codes created on first use in the chart, as the other posting services do); the fiscal period is the open one that contains the document
/// date, and a missing, closed or locked period refuses the operation with 422. An entry is booked once per document. The entries follow the
/// statutory book: Italian OIC 16 and Swiss FER 18 / CO art. 960a only differ in the rates and lives carried by the category and the books.
/// Callers run inside a transaction and save the changes.
/// </summary>
/// <param name="poster">The journal poster.</param>
/// <param name="defaults">The default accounts of the chart.</param>
/// <param name="categories">The categories.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="clock">The clock.</param>
public sealed class AssetLedgerPoster(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts defaults,
    IRepository<AssetCategory> categories,
    IRepository<LedgerAccount> accounts,
    IDateTimeProvider clock)
{
    /// <summary>The source type of the capitalization of an asset.</summary>
    public const string CapitalizationSource = "eam_fixed_asset";

    /// <summary>The source type of a valuation.</summary>
    public const string ValuationSource = "eam_asset_valuation";

    /// <summary>The source type of a disposal.</summary>
    public const string DisposalSource = "eam_asset_disposal";

    /// <summary>The source type of an improvement.</summary>
    public const string ImprovementSource = "eam_asset_improvement";

    /// <summary>The source type of a depreciation schedule.</summary>
    public const string DepreciationSource = "eam_depreciation_schedule";

    /// <summary>The journal source of a capitalized maintenance work order.</summary>
    public const string WorkOrderSource = "eam_maintenance_work_order";

    private const string FixedAssets = "Fixed assets";
    private const string AccumulatedDepreciationName = "Accumulated depreciation";
    private const string ImpairmentName = "Asset impairment losses";
    private const string ClearingName = "Fixed asset acquisition clearing";

    /// <summary>Posts the capitalization: debit the fixed asset, credit the cost account of the invoice line or the clearing account.</summary>
    /// <param name="asset">The capitalized asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostCapitalizationAsync(ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return PostCapitalizationCoreAsync(asset, cancellationToken);
    }

    /// <summary>Posts an impairment that goes to profit or loss.</summary>
    /// <param name="valuation">The valuation.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostImpairmentAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(valuation);
        ArgumentNullException.ThrowIfNull(asset);
        return PostImpairmentCoreAsync(valuation, asset, cancellationToken);
    }

    /// <summary>Posts a revaluation, or an impairment that is charged against the revaluation reserve.</summary>
    /// <param name="valuation">The valuation.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostRevaluationAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(valuation);
        ArgumentNullException.ThrowIfNull(asset);
        return PostRevaluationCoreAsync(valuation, asset, cancellationToken);
    }

    /// <summary>Posts the reversal of an impairment.</summary>
    /// <param name="valuation">The valuation.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostImpairmentReversalAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(valuation);
        ArgumentNullException.ThrowIfNull(asset);
        return PostImpairmentReversalCoreAsync(valuation, asset, cancellationToken);
    }

    /// <summary>Posts a disposal: accumulated depreciation, proceeds and loss on the debit side, the fixed asset and the gain on the credit side.</summary>
    /// <param name="disposal">The completed disposal.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostDisposalAsync(AssetDisposal disposal, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(disposal);
        ArgumentNullException.ThrowIfNull(asset);
        return PostDisposalCoreAsync(disposal, asset, cancellationToken);
    }

    /// <summary>Posts a capitalized improvement: debit the fixed asset, credit the acquisition clearing account.</summary>
    /// <param name="improvement">The improvement.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostImprovementAsync(AssetImprovement improvement, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(improvement);
        ArgumentNullException.ThrowIfNull(asset);
        return PostImprovementCoreAsync(improvement, asset, cancellationToken);
    }

    /// <summary>
    /// Posts the charge of a statutory depreciation schedule on the last day of its period (Laravel "AssetAccountingService::postDepreciationEntry"):
    /// debit the depreciation expense, credit the accumulated depreciation. The schedule is marked posted.
    /// </summary>
    /// <param name="schedule">The schedule.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostDepreciationAsync(DepreciationSchedule schedule, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(asset);
        return PostDepreciationCoreAsync(schedule, asset, cancellationToken);
    }

    /// <summary>Posts the capitalized cost of a maintenance work order: the asset against the acquisition clearing account.</summary>
    /// <param name="order">The completed work order.</param>
    /// <param name="asset">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostWorkOrderImprovementAsync(MaintenanceWorkOrder order, ManagedAsset asset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(asset);
        return PostWorkOrderImprovementCoreAsync(order, asset, cancellationToken);
    }

    private static string Describe(string verb, string number) => $"{verb} ({number})";

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) => new()
    {
        AccountId = account,
        DebitAmount = AssetFormat.Round2(debit),
        CreditAmount = AssetFormat.Round2(credit),
        Description = description,
    };

    private static void MarkPosted(AssetValuation valuation, Guid? entryId)
    {
        valuation.Status = "posted";
        valuation.JournalEntryId = entryId;
    }

    private async Task<Guid?> PostCapitalizationCoreAsync(ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(asset.CapitalizedCost);
        if (amount <= 0m)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var credit = await CapitalizationCreditAsync(asset, category, cancellationToken).ConfigureAwait(false);
        var date = asset.CapitalizationDate ?? DateOnly.FromDateTime(clock.UtcNow);
        return await PostAsync(
            (CapitalizationSource, asset.Id),
            date,
            "EAM-CAP",
            $"Asset capitalization: {asset.AssetNumber} - {asset.Name}",
            asset.AssetNumber,
            [Line(assetAccount, amount, 0m, Describe("Dr fixed asset", asset.AssetNumber)), Line(credit, 0m, amount, Describe("Cr acquisition clearing", asset.AssetNumber))],
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostDepreciationCoreAsync(DepreciationSchedule schedule, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(schedule.DepreciationAmount);
        if (amount <= 0m || schedule.JournalEntryId is not null || !string.Equals(schedule.LedgerType, AssetLedgers.Statutory, StringComparison.Ordinal))
        {
            return null;
        }

        var period = DepreciationPeriod.TryParse(schedule.PeriodCode, schedule.PeriodType) ?? throw AssetManagementErrors.InvalidDepreciationPeriod(schedule.PeriodCode, schedule.PeriodType);
        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var expense = await AccountAsync(category.GlDepreciationExpenseCode, "Depreciation expense", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var accumulated = await AccountAsync(category.GlAccumulatedDepreciationCode, AccumulatedDepreciationName, LedgerAccountTypes.Asset, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var id = await PostAsync(
            (DepreciationSource, schedule.Id),
            period.End,
            "EAM-DEP",
            $"Asset depreciation [{schedule.PeriodCode}]: {asset.AssetNumber}",
            asset.AssetNumber,
            [Line(expense, amount, 0m, Describe("Dr depreciation expense", asset.AssetNumber)), Line(accumulated, 0m, amount, Describe("Cr accumulated depreciation", asset.AssetNumber))],
            cancellationToken).ConfigureAwait(false);
        schedule.Status = "posted";
        schedule.JournalEntryId = id;
        schedule.PostedAt = clock.UtcNow;
        return id;
    }

    private async Task<Guid?> PostImpairmentCoreAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(valuation.ImpairmentLossAmount);
        if (amount <= 0m || valuation.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var loss = await AccountAsync(category.GlImpairmentAccountCode, ImpairmentName, LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var id = await PostAsync(
            (ValuationSource, valuation.Id),
            valuation.ValuationDate,
            "EAM-IMP",
            $"Asset impairment: {asset.AssetNumber}",
            valuation.ValuationNumber,
            [Line(loss, amount, 0m, Describe("Dr impairment loss", asset.AssetNumber)), Line(assetAccount, 0m, amount, Describe("Cr fixed asset", asset.AssetNumber))],
            cancellationToken).ConfigureAwait(false);
        MarkPosted(valuation, id);
        return id;
    }

    private async Task<Guid?> PostRevaluationCoreAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var delta = AssetFormat.Round2(valuation.AdjustmentAmount);
        if (delta == 0m || valuation.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var total = Math.Abs(delta);
        var reservePart = AssetFormat.Round2(Math.Abs(valuation.RevaluationReserveDelta));
        var profitLossPart = AssetFormat.Round2(total - reservePart);
        var upward = delta > 0m;
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var reserve = await AccountAsync(category.GlRevaluationReserveCode, "Asset revaluation reserve", LedgerAccountTypes.Equity, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var impairment = await AccountAsync(category.GlImpairmentAccountCode, ImpairmentName, LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines =
        [
            upward
                ? Line(assetAccount, total, 0m, Describe("Dr fixed asset", asset.AssetNumber))
                : Line(assetAccount, 0m, total, Describe("Cr fixed asset", asset.AssetNumber)),
        ];
        if (reservePart > 0m)
        {
            lines.Add(upward
                ? Line(reserve, 0m, reservePart, Describe("Cr revaluation reserve", asset.AssetNumber))
                : Line(reserve, reservePart, 0m, Describe("Dr revaluation reserve", asset.AssetNumber)));
        }

        if (profitLossPart > 0m)
        {
            lines.Add(upward
                ? Line(impairment, 0m, profitLossPart, Describe("Cr reversal of earlier losses", asset.AssetNumber))
                : Line(impairment, profitLossPart, 0m, Describe("Dr revaluation loss", asset.AssetNumber)));
        }

        var id = await PostAsync((ValuationSource, valuation.Id), valuation.ValuationDate, "EAM-REV", $"Asset revaluation: {asset.AssetNumber}", valuation.ValuationNumber, lines, cancellationToken).ConfigureAwait(false);
        MarkPosted(valuation, id);
        return id;
    }

    private async Task<Guid?> PostImpairmentReversalCoreAsync(AssetValuation valuation, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(valuation.AdjustmentAmount);
        if (amount <= 0m || valuation.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var impairment = await AccountAsync(category.GlImpairmentAccountCode, ImpairmentName, LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var id = await PostAsync(
            (ValuationSource, valuation.Id),
            valuation.ValuationDate,
            "EAM-IRV",
            $"Impairment reversal: {asset.AssetNumber}",
            valuation.ValuationNumber,
            [Line(assetAccount, amount, 0m, Describe("Dr fixed asset", asset.AssetNumber)), Line(impairment, 0m, amount, Describe("Cr impairment reversal", asset.AssetNumber))],
            cancellationToken).ConfigureAwait(false);
        MarkPosted(valuation, id);
        return id;
    }

    private async Task<Guid?> PostDisposalCoreAsync(AssetDisposal disposal, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var gross = AssetFormat.Round2(disposal.AssetCostAtDisposal);
        if (gross <= 0m || disposal.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var accumulated = AssetFormat.Round2(disposal.AccumulatedDepreciationAtDisposal);
        var netProceeds = AssetFormat.Round2(disposal.ProceedsAmount - disposal.DisposalCosts);
        var gainLoss = AssetFormat.Round2(disposal.GainLossAmount);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var accumulatedAccount = await AccountAsync(category.GlAccumulatedDepreciationCode, AccumulatedDepreciationName, LedgerAccountTypes.Asset, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var proceedsAccount = await AccountAsync(category.GlDisposalProceedsCode ?? DisposalDefaults.ProceedsCode, "Asset disposal proceeds", LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var gainAccount = await AccountAsync(category.GlDisposalGainLossCode, "Gain on asset disposal", LedgerAccountTypes.Revenue, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var lossAccount = category.GlDisposalLossCode is { } lossCode
            ? await AccountAsync(lossCode, "Loss on asset disposal", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false)
            : gainAccount;
        List<JournalPostingLine> lines = [];
        if (accumulated > 0m)
        {
            lines.Add(Line(accumulatedAccount, accumulated, 0m, Describe("Dr accumulated depreciation", asset.AssetNumber)));
        }

        if (netProceeds > 0m)
        {
            lines.Add(Line(proceedsAccount, netProceeds, 0m, Describe("Dr disposal proceeds", asset.AssetNumber)));
        }

        if (gainLoss < 0m)
        {
            lines.Add(Line(lossAccount, AssetFormat.Round2(Math.Abs(gainLoss)), 0m, Describe("Dr loss on disposal", asset.AssetNumber)));
        }

        lines.Add(Line(assetAccount, 0m, gross, Describe("Cr fixed asset", asset.AssetNumber)));
        if (gainLoss > 0m)
        {
            lines.Add(Line(gainAccount, 0m, gainLoss, Describe("Cr gain on disposal", asset.AssetNumber)));
        }

        if (netProceeds < 0m)
        {
            lines.Add(Line(proceedsAccount, 0m, AssetFormat.Round2(Math.Abs(netProceeds)), Describe("Cr disposal costs exceeding proceeds", asset.AssetNumber)));
        }

        var id = await PostAsync((DisposalSource, disposal.Id), disposal.DisposalDate, "EAM-DSP", $"Asset disposal ({disposal.DisposalType}): {asset.AssetNumber}", disposal.DisposalNumber, lines, cancellationToken).ConfigureAwait(false);
        disposal.JournalEntryId = id;
        return id;
    }

    private async Task<Guid?> PostImprovementCoreAsync(AssetImprovement improvement, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(improvement.Amount);
        if (amount <= 0m || improvement.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var clearing = await AccountAsync(category.GlClearingAccountCode, ClearingName, LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var id = await PostAsync(
            (ImprovementSource, improvement.Id),
            improvement.ImprovementDate,
            "EAM-IMP",
            $"Capital improvement {improvement.ImprovementNumber}: {asset.AssetNumber}",
            improvement.ImprovementNumber,
            [Line(assetAccount, amount, 0m, Describe("Dr fixed asset", asset.AssetNumber)), Line(clearing, 0m, amount, Describe("Cr acquisition clearing", improvement.ImprovementNumber))],
            cancellationToken).ConfigureAwait(false);
        improvement.JournalEntryId = id;
        return id;
    }

    private async Task<Guid?> PostWorkOrderImprovementCoreAsync(MaintenanceWorkOrder order, ManagedAsset asset, CancellationToken cancellationToken)
    {
        var amount = AssetFormat.Round2(order.TotalCost);
        if (amount <= 0m || order.JournalEntryId is not null)
        {
            return null;
        }

        var category = await CategoryAsync(asset, cancellationToken).ConfigureAwait(false);
        var assetAccount = await AccountAsync(category.GlAssetAccountCode, FixedAssets, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var clearing = await AccountAsync(category.GlClearingAccountCode, ClearingName, LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
        var id = await PostAsync(
            (WorkOrderSource, order.Id),
            DateOnly.FromDateTime(order.CompletedAt ?? clock.UtcNow),
            "EAM-UPG",
            $"Capitalized improvement {order.WorkOrderNumber}: {asset.AssetNumber}",
            order.WorkOrderNumber,
            [Line(assetAccount, amount, 0m, Describe("Dr fixed asset", asset.AssetNumber)), Line(clearing, 0m, amount, Describe("Cr acquisition clearing", order.WorkOrderNumber))],
            cancellationToken).ConfigureAwait(false);
        order.JournalEntryId = id;
        return id;
    }

    private async Task<Guid?> PostAsync((string Type, Guid Id) source, DateOnly date, string prefix, string description, string number, IReadOnlyList<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var posted = await poster.PostAsync(new SourcePosting(source.Type, source.Id, date, description, lines, number, SourcePosting.NewEntryNumber(prefix)), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private Task<Guid> AccountAsync(string code, string name, string type, string normalBalance, CancellationToken cancellationToken) =>
        defaults.ByCodeAsync(code, name, type, normalBalance, cancellationToken);

    private async Task<Guid> CapitalizationCreditAsync(ManagedAsset asset, AssetCategory category, CancellationToken cancellationToken)
    {
        var chosen = asset.CapitalizationAccountId is { } accountId && await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false) ? accountId : (Guid?)null;
        return chosen ?? await AccountAsync(category.GlClearingAccountCode, ClearingName, LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AssetCategory> CategoryAsync(ManagedAsset asset, CancellationToken cancellationToken) =>
        await categories.GetByIdAsync(asset.CategoryId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.CategoryNotFound();
}
