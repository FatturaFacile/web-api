// <copyright file="ProductionLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ProductionMasterData.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Posts production to the general ledger and keeps the work in progress ledger.</summary>
/// <param name="poster">The journal poster.</param>
/// <param name="accounts">The posting accounts.</param>
/// <param name="manufacturing">The accounts the company chose for manufacturing.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="wip">The work in progress ledger.</param>
public sealed class ProductionLedger(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    ManufacturingAccounts manufacturing,
    FiscalPeriodResolver periods,
    IRepository<ProductionWipTransaction> wip)
{
    private const string Subledger = "MFG";

    /// <summary>Refuses a date without an open, unlocked fiscal period.</summary>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task EnsureOpenAsync(DateOnly date, CancellationToken cancellationToken) =>
        _ = await periods.ForDateAsync(date, Subledger, cancellationToken).ConfigureAwait(false);

    /// <summary>Components into work in progress.</summary>
    /// <param name="order">The order.</param>
    /// <param name="amount">The value.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="movementId">The material movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, when there is a value.</returns>
    public Task<Guid?> PostIssueAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid movementId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PostIssueCoreAsync(order, amount, date, movementId, cancellationToken);
    }

    /// <summary>Labour and overhead absorbed into work in progress.</summary>
    /// <param name="order">The order.</param>
    /// <param name="confirmation">The confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, when there is a value.</returns>
    public Task<Guid?> PostConversionAsync(ManufacturingProductionOrder order, ProductionOperationConfirmation confirmation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(confirmation);
        return PostConversionCoreAsync(order, confirmation, cancellationToken);
    }

    /// <summary>Output from work in progress into finished goods.</summary>
    /// <param name="order">The order.</param>
    /// <param name="amount">The value.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="movementId">The material movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, when there is a value.</returns>
    public Task<Guid?> PostReceiptAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid movementId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PostReceiptCoreAsync(order, amount, date, movementId, cancellationToken);
    }

    /// <summary>Clears the work in progress of a closed order to the variance accounts.</summary>
    /// <param name="order">The order.</param>
    /// <param name="variances">The variance of each cost element.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, when there is a variance.</returns>
    public Task<Guid?> PostVariancesAsync(ManufacturingProductionOrder order, IReadOnlyList<ProductionOrderCost> variances, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(variances);
        return PostVariancesCoreAsync(order, variances, date, cancellationToken);
    }

    /// <summary>Posts a manual absorption of labour, machine time or overhead into work in progress.</summary>
    /// <param name="order">The order.</param>
    /// <param name="entryType">The costing entry type.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="description">The description.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid?> PostAbsorptionAsync(ManufacturingProductionOrder order, string entryType, decimal amount, DateOnly date, string description, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PostAbsorptionCoreAsync(order, entryType, amount, date, description, cancellationToken);
    }

    /// <summary>Accrues the service of a subcontractor: work in progress against goods received not invoiced.</summary>
    /// <param name="order">The order.</param>
    /// <param name="amount">The service cost.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="sourceId">The confirmation of the receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostSubcontractServiceAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid sourceId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PostSubcontractServiceCoreAsync(order, amount, date, sourceId, cancellationToken);
    }

    /// <summary>Posts the work in progress capitalised into the finished goods.</summary>
    /// <param name="order">The order.</param>
    /// <param name="amount">The amount; negative when the actual cost is below the standard.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry, or <see langword="null"/> when there is nothing to post.</returns>
    public Task<Guid?> PostCapitalizationAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PostCapitalizationCoreAsync(order, amount, date, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Description = description };

    private Task<Guid> AbsorbedAccountAsync(string entryType, string name, CancellationToken cancellationToken)
    {
        if (string.Equals(entryType, LedgerContract.MachineTime, StringComparison.Ordinal))
        {
            return accounts.ByCodeAsync("5830", name, LedgerAccountTypes.Expense, NormalBalances.Credit, cancellationToken);
        }

        var role = string.Equals(entryType, LedgerContract.LaborTime, StringComparison.Ordinal) ? ManufacturingAccounts.LaborAbsorbed : ManufacturingAccounts.OverheadAbsorbed;
        return manufacturing.IdAsync(role, cancellationToken);
    }

    private Task<Guid> WipAccountAsync(CancellationToken cancellationToken) =>
        manufacturing.IdAsync(ManufacturingAccounts.Wip, cancellationToken);

    private async Task<Guid?> PostAsync(
        ManufacturingProductionOrder order,
        (string Type, Guid Id, string Prefix, string Kind) source,
        DateOnly date,
        string description,
        (IReadOnlyList<JournalPostingLine> Lines, decimal WipDelta) posting,
        CancellationToken cancellationToken)
    {
        await EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(source.Type, source.Id, date, description, posting.Lines, order.OrderNumber, SourcePosting.NewEntryNumber("MFG-" + source.Prefix)),
            cancellationToken).ConfigureAwait(false);
        if (posting.WipDelta != 0m)
        {
            await wip.AddAsync(
                new ProductionWipTransaction
                {
                    ProductionOrderId = order.Id,
                    TransactionType = source.Kind,
                    Amount = posting.WipDelta,
                    SourceType = source.Type,
                    SourceId = source.Id,
                    JournalEntryId = posted.Entry.Id,
                    PostingDate = date,
                },
                cancellationToken).ConfigureAwait(false);
        }

        return posted.Entry.Id;
    }

    private async Task<Guid?> PostIssueCoreAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid movementId, CancellationToken cancellationToken)
    {
        var value = ProductionAmounts.Money(amount);
        if (value <= 0m)
        {
            return null;
        }

        var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
        var raw = await manufacturing.IdAsync(ManufacturingAccounts.RawMaterial, cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            Line(work, value, 0m, $"WIP ({order.OrderNumber})"),
            Line(raw, 0m, value, $"Raw materials ({order.OrderNumber})"),
        ];
        return await PostAsync(order, ("mfg_material_movement", movementId, "ISS", "material"), date, $"Components issued: {order.OrderNumber}", (lines, value), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostConversionCoreAsync(ManufacturingProductionOrder order, ProductionOperationConfirmation confirmation, CancellationToken cancellationToken)
    {
        var total = confirmation.LaborCost + confirmation.OverheadCost;
        if (total <= 0m)
        {
            return null;
        }

        var lines = new List<JournalPostingLine> { Line(await WipAccountAsync(cancellationToken).ConfigureAwait(false), total, 0m, $"WIP ({order.OrderNumber})") };
        if (confirmation.LaborCost > 0m)
        {
            var labor = await manufacturing.IdAsync(ManufacturingAccounts.LaborAbsorbed, cancellationToken).ConfigureAwait(false);
            lines.Add(Line(labor, 0m, confirmation.LaborCost, $"Labour absorbed ({order.OrderNumber})"));
        }

        if (confirmation.OverheadCost > 0m)
        {
            var overhead = await manufacturing.IdAsync(ManufacturingAccounts.OverheadAbsorbed, cancellationToken).ConfigureAwait(false);
            lines.Add(Line(overhead, 0m, confirmation.OverheadCost, $"Overhead absorbed ({order.OrderNumber})"));
        }

        return await PostAsync(order, ("mfg_operation_confirmation", confirmation.Id, "CNF", "conversion"), confirmation.PostingDate, $"Operation confirmed: {order.OrderNumber}", (lines, total), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostReceiptCoreAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid movementId, CancellationToken cancellationToken)
    {
        if (amount <= 0m)
        {
            return null;
        }

        var goods = await manufacturing.IdAsync(ManufacturingAccounts.FinishedGoods, cancellationToken).ConfigureAwait(false);
        var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            Line(goods, amount, 0m, $"Finished goods ({order.OrderNumber})"),
            Line(work, 0m, amount, $"WIP ({order.OrderNumber})"),
        ];
        return await PostAsync(order, ("mfg_material_movement", movementId, "RCP", "output"), date, $"Output received: {order.OrderNumber}", (lines, -amount), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostAbsorptionCoreAsync(ManufacturingProductionOrder order, string entryType, decimal amount, DateOnly date, string description, CancellationToken cancellationToken)
    {
        var name = entryType switch
        {
            LedgerContract.LaborTime => "Production labour absorbed",
            LedgerContract.MachineTime => "Production machine time absorbed",
            _ => "Production overhead absorbed",
        };
        var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
        var absorbed = await AbsorbedAccountAsync(entryType, name, cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            Line(work, amount, 0m, $"WIP ({order.OrderNumber})"),
            Line(absorbed, 0m, amount, $"{name} ({order.OrderNumber})"),
        ];
        return await PostAsync(order, ("mfg_wip_posting", Guid.CreateVersion7(), "ABS", "conversion"), date, description, (lines, amount), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostSubcontractServiceCoreAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, Guid sourceId, CancellationToken cancellationToken)
    {
        if (amount <= 0m)
        {
            return null;
        }

        var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
        var accrual = await manufacturing.IdAsync("subcontract_accrual", cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            Line(work, amount, 0m, $"WIP ({order.OrderNumber})"),
            Line(accrual, 0m, amount, $"Subcontracted processing ({order.OrderNumber})"),
        ];
        return await PostAsync(order, ("mfg_subcontract_receipt", sourceId, "SUB", "subcontract"), date, $"Subcontracted processing received: {order.OrderNumber}", (lines, amount), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostCapitalizationCoreAsync(ManufacturingProductionOrder order, decimal amount, DateOnly date, CancellationToken cancellationToken)
    {
        if (amount == 0m)
        {
            return null;
        }

        var goods = await manufacturing.IdAsync(ManufacturingAccounts.FinishedGoods, cancellationToken).ConfigureAwait(false);
        var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] lines =
        [
            Line(goods, Math.Max(0m, amount), Math.Max(0m, -amount), $"Finished goods at actual cost ({order.OrderNumber})"),
            Line(work, Math.Max(0m, -amount), Math.Max(0m, amount), $"WIP ({order.OrderNumber})"),
        ];
        return await PostAsync(order, ("mfg_production_order_capitalisation", order.Id, "CAP", "output"), date, $"Finished goods at actual cost: {order.OrderNumber}", (lines, -amount), cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostVariancesCoreAsync(ManufacturingProductionOrder order, IReadOnlyList<ProductionOrderCost> variances, DateOnly date, CancellationToken cancellationToken)
    {
        var lines = new List<JournalPostingLine>();
        var net = 0m;
        foreach (var variance in variances.Where(v => v.Variance != 0m))
        {
            var element = variance.CostType switch { "material" => "material", "labor" => "labor", "overhead" => "overhead", _ => "subcontract" };
            var account = await manufacturing.IdAsync(element + "_variance", cancellationToken).ConfigureAwait(false);
            lines.Add(Line(account, Math.Max(0m, variance.Variance), Math.Max(0m, -variance.Variance), $"{variance.CostType} variance ({order.OrderNumber})"));
            net += variance.Variance;
        }

        if (lines.Count == 0)
        {
            return null;
        }

        if (net != 0m)
        {
            var work = await WipAccountAsync(cancellationToken).ConfigureAwait(false);
            lines.Add(Line(work, Math.Max(0m, -net), Math.Max(0m, net), $"WIP settlement ({order.OrderNumber})"));
        }

        return await PostAsync(order, ("mfg_production_order", order.Id, "VAR", "variance"), date, $"Production variances: {order.OrderNumber}", (lines, -net), cancellationToken).ConfigureAwait(false);
    }
}
