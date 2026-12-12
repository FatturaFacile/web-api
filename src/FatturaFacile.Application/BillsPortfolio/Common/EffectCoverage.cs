// <copyright file="EffectCoverage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Links a new effect with the schedule (Laravel "ScheduleCoverage"): a receivable effect covers customer invoice installments, a
/// payable bill settles supplier open items. The changes are not saved here.
/// </summary>
/// <param name="portfolio">The open installments.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="payables">The supplier side of the settlement.</param>
/// <param name="currentUser">The current user.</param>
public sealed class EffectCoverage(
    InstallmentPortfolio portfolio,
    IRepository<EffectAllocation> allocations,
    PortfolioPayables payables,
    ICurrentUserService currentUser)
{
    private const string OffsetType = "effect_offset";

    /// <summary>Covers customer invoice installments.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="rows">The installments and amounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the allocations are added.</returns>
    public Task CoverAsync(PortfolioEffect effect, IReadOnlyList<(Guid InstallmentId, decimal Amount)> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(rows);
        return CoverCoreAsync(effect, rows, cancellationToken);
    }

    /// <summary>Settles supplier open items with a payable bill.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="rows">The open items and amounts.</param>
    /// <param name="date">The day of the settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the items are updated.</returns>
    public Task SettlePayablesAsync(PortfolioEffect effect, IReadOnlyList<(Guid ItemId, decimal Amount)> rows, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(rows);
        return SettleCoreAsync(effect, rows, date, cancellationToken);
    }

    private static decimal Money(decimal value) => StampDutyCalculator.Round(value);

    private static void Guard(IEnumerable<Guid> ids, decimal total, PortfolioEffect effect)
    {
        var all = ids.ToList();
        if (new HashSet<Guid>(all).Count != all.Count)
        {
            throw BillsPortfolioErrors.DuplicateAllocation();
        }

        if (total > effect.Amount)
        {
            throw BillsPortfolioErrors.AboveEffect(effect.Amount, total);
        }
    }

    private static void Check(PayableOpenItem item, PortfolioEffect effect, decimal amount)
    {
        if (item.SupplierId != effect.SupplierId)
        {
            throw BillsPortfolioErrors.OpenItemSupplierMismatch();
        }

        if (!string.Equals(item.Kind, PayableKinds.Invoice, StringComparison.Ordinal) || !string.Equals(item.Status, PayableItemStatuses.Open, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.OpenItemNotPayable(item.Status);
        }

        // Laravel does not compare currencies; offsetting a debt with a bill in another currency would corrupt the balance.
        if (!string.Equals(item.Currency, effect.Currency, StringComparison.Ordinal))
        {
            throw BillsPortfolioErrors.OpenItemCurrencyMismatch();
        }

        if (amount <= 0m || amount > item.OpenAmount)
        {
            throw BillsPortfolioErrors.AboveOpen(item.OpenAmount, amount);
        }
    }

    private async Task CoverCoreAsync(PortfolioEffect effect, IReadOnlyList<(Guid InstallmentId, decimal Amount)> rows, CancellationToken cancellationToken)
    {
        Guard(rows.Select(r => r.InstallmentId), rows.Sum(r => Money(r.Amount)), effect);
        foreach (var (id, requested) in rows)
        {
            var amount = Money(requested);
            var open = (await portfolio.OpenAsync(customerId: null, currency: null, dueFrom: null, dueTo: null, installmentId: id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                ?? throw BillsPortfolioErrors.InstallmentNotOpen();
            if (open.Invoice.ContactId != effect.CustomerId)
            {
                throw BillsPortfolioErrors.InstallmentCustomerMismatch();
            }

            if (!string.Equals(open.Invoice.Currency, effect.Currency, StringComparison.Ordinal))
            {
                throw BillsPortfolioErrors.InstallmentCurrencyMismatch();
            }

            if (amount <= 0m || amount > open.OpenAmount)
            {
                throw BillsPortfolioErrors.AboveOpen(open.OpenAmount, amount);
            }

            var allocation = new EffectAllocation(effect.Id, PortfolioAllocationKinds.CoversReceivable, amount);
            allocation.CoverInstallment(id, open.Invoice.Id);
            await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SettleCoreAsync(PortfolioEffect effect, IReadOnlyList<(Guid ItemId, decimal Amount)> rows, DateOnly date, CancellationToken cancellationToken)
    {
        Guard(rows.Select(r => r.ItemId), rows.Sum(r => Money(r.Amount)), effect);
        foreach (var (id, requested) in rows)
        {
            var amount = Money(requested);
            var item = await payables.Items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.OpenItemNotFound();
            Check(item, effect, amount);
            var paymentId = await ApplyAsync(item, effect, amount, date, cancellationToken).ConfigureAwait(false);
            var allocation = new EffectAllocation(effect.Id, PortfolioAllocationKinds.CoversPayable, amount);
            allocation.SettleOpenItem(item.Id, paymentId);
            await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Guid?> ApplyAsync(PayableOpenItem item, PortfolioEffect effect, decimal amount, DateOnly date, CancellationToken cancellationToken)
    {
        Guid? paymentId = null;
        if (item.PassiveInvoiceId is { } invoiceId)
        {
            var invoice = await payables.Invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.OpenItemNotFound();
            var note = "Payable bill " + effect.EffectNumber;
            var payment = await payables.Recorder.RecordAsync(invoice, amount, date, OffsetType, note, cancellationToken).ConfigureAwait(false);
            payment.SetDetails(invoice.Currency, effect.ProtocolNumber, note);
            paymentId = payment.Id;
            payables.Invoices.Update(invoice);
            _ = await payables.Synchronizer.SyncInvoiceAsync(invoice, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            item.ApplyManualSettlement(amount, 0m);
            item.MoveTo(item.HasOpenBalance ? PayableItemStatuses.Open : PayableItemStatuses.Paid);
        }

        payables.Items.Update(item);
        await payables.Events.RecordAsync(
            item,
            OffsetType,
            PayableItemStatuses.Open,
            item.Status,
            effect.ProtocolNumber,
            currentUser.UserId,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["effect_id"] = effect.Id, ["amount"] = amount.ToString("0.00", CultureInfo.InvariantCulture) },
            cancellationToken).ConfigureAwait(false);
        return paymentId;
    }
}
