// <copyright file="GroupUnrealizedProfit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Phase 2: eliminates the unrealized profit of the intragroup stocks and fixed assets, with the deferred tax.</summary>
public static class GroupUnrealizedProfit
{
    /// <summary>The kind of a lot held in stock.</summary>
    public const string Inventory = "inventory";

    /// <summary>Calculates the unrealized profit and its journals.</summary>
    /// <param name="lots">The lots.</param>
    /// <param name="nodes">The entities.</param>
    /// <returns>The journals and the amounts of every lot; <c language="none">Upi</c> and <c language="none">Dta</c> are the group totals.</returns>
    public static (IReadOnlyList<GroupJournalDraft> Journals, IReadOnlyList<GroupLotResult> Lots, decimal Upi, decimal Dta) Calculate(
        IReadOnlyList<InventoryProfitLot> lots, IReadOnlyList<GroupNodeInfo> nodes)
    {
        ArgumentNullException.ThrowIfNull(lots);
        ArgumentNullException.ThrowIfNull(nodes);
        var byId = nodes.ToDictionary(n => n.Id);
        var books = new Books();
        foreach (var lot in lots)
        {
            var seller = byId.GetValueOrDefault(lot.SellerNodeId);
            var buyer = byId.GetValueOrDefault(lot.BuyerNodeId);
            var amounts = Amounts(lot);
            var dta = GroupMath.PercentOf(amounts.Net, lot.BuyerTaxRatePct);
            books.Results.Add(new GroupLotResult { Id = lot.Id, Upi = amounts.Gain, Dta = dta, Depreciation = amounts.Depreciation });
            if (seller is null || buyer is null)
            {
                continue;
            }

            var factor = PartyShare(seller) * PartyShare(buyer);
            if (factor != 0m)
            {
                Book(books, lot, seller, buyer, amounts, factor);
            }
        }

        List<GroupJournalDraft> journals = [];
        AddJournal(journals, "phase_2_upi_inventory", "UPI_INVENTORY", books.InventoryLines);
        AddJournal(journals, "phase_2_upi_fixed_assets", "UPI_FIXED_ASSETS", books.Fixed);
        AddJournal(journals, "phase_2_deferred_tax", "DEFERRED_TAX", books.Tax);
        return (journals, books.Results, books.Upi, books.Dta);
    }

    /// <summary>The unrealized profit of one lot, before the share of the parties.</summary>
    /// <param name="lot">The lot.</param>
    /// <returns>The profit, the depreciation to reverse, what is left and the margin in percent.</returns>
    public static (decimal Gain, decimal Depreciation, decimal Net, decimal MarginPct) Amounts(InventoryProfitLot lot)
    {
        ArgumentNullException.ThrowIfNull(lot);
        var value = GroupMath.Round(lot.RemainingValue);
        if (string.Equals(lot.Kind, Inventory, StringComparison.Ordinal))
        {
            var profit = GroupMath.PercentOf(value, lot.SellerMarginPct);
            return (profit, 0m, profit, GroupMath.Round(lot.SellerMarginPct));
        }

        var gain = lot.SellerCarryingValue is { } carrying ? value - carrying : GroupMath.PercentOf(value, lot.SellerMarginPct);
        var margin = value == 0m ? 0m : GroupMath.Round(gain / value * 100m);
        var depreciation = 0m;
        if (lot.UsefulLifeYears is { } life && life > 0 && gain > 0m && lot.YearsElapsed is { } elapsed)
        {
            depreciation = GroupMath.Round(GroupMath.Round(gain / life) * Math.Min(elapsed, life));
        }

        return (gain, depreciation, gain - depreciation, margin);
    }

    /// <summary>The share of a party in the elimination: all of a fully consolidated entity, the effective share of the others.</summary>
    /// <param name="node">The party.</param>
    /// <returns>A share between 0 and 1.</returns>
    public static decimal PartyShare(GroupNodeInfo node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return string.Equals(node.Method, GroupConsolidationVocabulary.MethodFull, StringComparison.Ordinal) ? 1m : node.EffectivePct / 100m;
    }

    private static bool IsAtEquity(GroupNodeInfo node) => string.Equals(node.Method, GroupConsolidationVocabulary.MethodEquity, StringComparison.Ordinal);

    private static void AddJournal(List<GroupJournalDraft> journals, string phase, string key, List<GroupJournalLineDraft> lines)
    {
        if (lines.Count > 0)
        {
            journals.Add(new GroupJournalDraft { Phase = phase, DescriptionKey = key, Parameters = new Dictionary<string, string>(StringComparer.Ordinal), Lines = lines });
        }
    }

    private static void Book(Books books, InventoryProfitLot lot, GroupNodeInfo seller, GroupNodeInfo buyer, (decimal Gain, decimal Depreciation, decimal Net, decimal MarginPct) amounts, decimal factor)
    {
        var gain = GroupMath.Round(amounts.Gain * factor);
        var reference = "lot:" + lot.Id.ToString();
        var isStock = string.Equals(lot.Kind, Inventory, StringComparison.Ordinal);
        var lines = isStock ? books.InventoryLines : books.Fixed;
        var formula = string.Create(CultureInfo.InvariantCulture, $"{lot.RemainingValue:0.0000} x {amounts.MarginPct:0.0000}% x {factor:0.000000}");
        var gainAccount = isStock ? GroupAccounts.CostOfSales : GroupAccounts.IntragroupGain;
        var assetAccount = isStock ? GroupAccounts.Inventory : GroupAccounts.FixedAssets;
        lines.Add(Line(IsAtEquity(seller) ? GroupAccounts.EquityMethodIncome : gainAccount, seller.Id, gain, buyer.Id, formula, reference));
        lines.Add(Line(IsAtEquity(buyer) ? GroupAccounts.InvestmentAssociates : assetAccount, buyer.Id, -gain, seller.Id, formula, reference));
        books.Upi += gain;
        var depreciation = GroupMath.Round(amounts.Depreciation * factor);
        if (!isStock && depreciation > 0m)
        {
            var text = string.Create(CultureInfo.InvariantCulture, $"{amounts.Gain:0.0000} / {lot.UsefulLifeYears} years x {lot.YearsElapsed} years x {factor:0.000000}");
            lines.Add(Line(GroupAccounts.AccumulatedDepreciation, buyer.Id, depreciation, seller.Id, text, reference));
            lines.Add(Line(GroupAccounts.Depreciation, buyer.Id, -depreciation, seller.Id, text, reference));
        }

        var tax = GroupMath.Round(GroupMath.PercentOf(amounts.Net, lot.BuyerTaxRatePct) * factor);
        if (tax > 0m)
        {
            var text = string.Create(CultureInfo.InvariantCulture, $"{amounts.Net:0.0000} x {lot.BuyerTaxRatePct:0.0000}% x {factor:0.000000}");
            books.Tax.Add(Line(GroupAccounts.DeferredTaxAssets, buyer.Id, tax, seller.Id, text, reference));
            books.Tax.Add(Line(GroupAccounts.DeferredTaxResult, buyer.Id, -tax, seller.Id, text, reference));
            books.Dta += tax;
        }
    }

    private static GroupJournalLineDraft Line(string account, Guid node, decimal amount, Guid counterparty, string formula, string reference) =>
        new() { AccountCode = account, NodeId = node, Amount = amount, CounterpartyNodeId = counterparty, Formula = formula, SourceRef = reference };

    private sealed class Books
    {
        public List<GroupJournalLineDraft> InventoryLines { get; } = [];

        public List<GroupJournalLineDraft> Fixed { get; } = [];

        public List<GroupJournalLineDraft> Tax { get; } = [];

        public List<GroupLotResult> Results { get; } = [];

        public decimal Upi { get; set; }

        public decimal Dta { get; set; }
    }
}
