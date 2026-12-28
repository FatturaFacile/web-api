// <copyright file="PosLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Books one balanced entry per Z closure: debits for what each tender collected, credits for revenue and output VAT of the sales
/// paid at the till, the receivable settled by the invoiced ones (their invoice booked its own revenue), the cash rounding, the
/// drawer movements through a clearing account and the cash over or short.
/// </summary>
/// <param name="poster">The ledger.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="returns">The returns settled in the shifts.</param>
[SuppressMessage("Major Code Smell", "S1200:Classes should not be coupled to too many other classes", Justification = "One entry, many accounts.")]
public sealed class PosLedger(LedgerSourcePoster poster, LedgerDefaultAccounts accounts, ITenantCalendar calendar, IRepository<RetailReturn> returns)
{
    /// <summary>Books the entry of a shift; the caller runs it inside a transaction.</summary>
    /// <param name="session">The shift.</param>
    /// <param name="data">Its sales.</param>
    /// <param name="cashDifference">The counted minus the expected cash.</param>
    /// <param name="reportNumber">The Z report number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or null when there is nothing to book.</returns>
    public Task<Guid?> PostAsync(PosSession session, PosShiftData data, decimal cashDifference, string reportNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(data);
        return PostCoreAsync(session, data, cashDifference, reportNumber, cancellationToken);
    }

    /// <summary>
    /// Takes the revenue and tax of a sale back from the booking of its closed shift, because an invoice now books them;
    /// the caller runs it inside a transaction.
    /// </summary>
    /// <param name="order">The sale.</param>
    /// <param name="customerId">The customer of the invoice.</param>
    /// <param name="orderLines">The lines of the sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReclassifyAsync(PosOrder order, Guid customerId, IReadOnlyList<PosOrderLine> orderLines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(orderLines);
        return ReclassifyCoreAsync(order, customerId, orderLines, cancellationToken);
    }

    private static void Add(List<JournalPostingLine> lines, Guid account, decimal debit, string description, Guid? customer = null)
    {
        if (debit == 0m)
        {
            return;
        }

        lines.Add(new JournalPostingLine
        {
            AccountId = account,
            DebitAmount = Math.Max(debit, 0m),
            CreditAmount = Math.Max(-debit, 0m),
            Description = description,
            PartnerType = customer is null ? null : SalesJournalLine.CustomerPartner,
            PartnerId = customer,
        });
    }

    private async Task<Guid> TenderAccountAsync(string tender, CancellationToken cancellationToken) => tender switch
    {
        PosTenderTypes.Cash => await accounts.CashAsync(cancellationToken).ConfigureAwait(false),
        PosTenderTypes.CardEft => await AssetAsync("1090", "POS card clearing (Incassi carte POS)", cancellationToken).ConfigureAwait(false),
        PosTenderTypes.Twint => await AssetAsync("1091", "TWINT clearing (Incassi TWINT)", cancellationToken).ConfigureAwait(false),
        PosTenderTypes.GiftCard => await accounts.LiabilityAsync("2310", "Gift cards and vouchers liability (Buoni regalo)", cancellationToken).ConfigureAwait(false),
        PosTenderTypes.LoyaltyPoints => await accounts.LiabilityAsync("2320", "Loyalty points liability (Punti fedelta)", cancellationToken).ConfigureAwait(false),
        _ => await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false),
    };

    private Task<Guid> AssetAsync(string code, string name, CancellationToken cancellationToken) =>
        accounts.ByCodeAsync(code, name, LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken);

    private async Task SalesAsync(List<JournalPostingLine> lines, PosShiftData data, CancellationToken cancellationToken)
    {
        var customers = data.Orders.ToDictionary(o => o.Id, o => o.CustomerId);
        var invoiced = data.Orders.Where(o => string.Equals(o.Status, PosOrderStatuses.Invoiced, StringComparison.Ordinal)).Select(o => o.Id).ToHashSet();

        // What an invoice holds open stays on the customer account: it books nothing here.
        var collected = data.Payments
            .Where(p => !(invoiced.Contains(p.PosOrderId) && string.Equals(p.TenderType, PosTenderTypes.CustomerAccount, StringComparison.Ordinal)))
            .ToList();
        foreach (var group in collected.GroupBy(
            p => (p.TenderType, Customer: string.Equals(p.TenderType, PosTenderTypes.CustomerAccount, StringComparison.Ordinal) ? customers[p.PosOrderId] : null)))
        {
            var account = await TenderAccountAsync(group.Key.TenderType, cancellationToken).ConfigureAwait(false);
            Add(lines, account, group.Sum(p => p.Amount), "POS " + group.Key.TenderType, group.Key.Customer);
        }

        foreach (var group in PosTotals.ByRate(data.Lines.Where(l => !invoiced.Contains(l.PosOrderId))))
        {
            var rate = group.Rate.ToString("0.##", CultureInfo.InvariantCulture);
            var revenue = await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
            Add(lines, revenue, -group.Net, $"POS sales {rate}%");
            if (group.Vat != 0m)
            {
                Add(lines, await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false), -group.Vat, $"POS VAT {rate}%");
            }
        }

        foreach (var group in data.Orders.Where(o => invoiced.Contains(o.Id)).GroupBy(o => o.CustomerId))
        {
            var ids = group.Select(o => o.Id).ToHashSet();
            var settled = collected.Where(p => ids.Contains(p.PosOrderId)).Sum(p => p.Amount) - group.Sum(o => o.CashRoundingAdjustment);
            if (settled != 0m)
            {
                Add(lines, await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false), -settled, "POS invoices paid at the till", group.Key);
            }
        }

        var rounding = data.Orders.Sum(o => o.CashRoundingAdjustment);
        if (rounding != 0m)
        {
            Add(lines, await accounts.RoundingAsync(cancellationToken).ConfigureAwait(false), -rounding, "POS cash rounding");
        }
    }

    private async Task ReturnsAsync(List<JournalPostingLine> lines, Guid sessionId, CancellationToken cancellationToken)
    {
        var given = await returns.ListAsync(r => r.PosSessionId == sessionId, cancellationToken).ConfigureAwait(false);
        if (given.Count == 0)
        {
            return;
        }

        Add(lines, await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false), given.Sum(r => r.TotalNet), "POS returns");
        var tax = given.Sum(r => r.TotalTax);
        if (tax != 0m)
        {
            Add(lines, await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false), tax, "POS returns VAT");
        }

        var recredited = given.Sum(r => r.GiftCardRefunded);
        if (recredited != 0m)
        {
            var liability = await TenderAccountAsync(PosTenderTypes.GiftCard, cancellationToken).ConfigureAwait(false);
            Add(lines, liability, -recredited, "POS refunds to gift cards");
        }

        foreach (var group in given.GroupBy(r => r.RefundMethod, StringComparer.Ordinal))
        {
            var cash = string.Equals(group.Key, RetailRefundMethods.Cash, StringComparison.Ordinal);
            var tender = group.Key switch
            {
                RetailRefundMethods.Cash => PosTenderTypes.Cash,
                RetailRefundMethods.Card => PosTenderTypes.CardEft,
                RetailRefundMethods.StoreCredit => PosTenderTypes.GiftCard,
                _ => PosTenderTypes.CustomerAccount,
            };
            var account = await TenderAccountAsync(tender, cancellationToken).ConfigureAwait(false);
            Add(lines, account, -group.Sum(r => cash ? r.CashRefunded : r.OtherRefunded), "POS refunds " + group.Key);
            var rounding = cash ? group.Sum(r => r.TotalGross - r.GiftCardRefunded - r.CashRefunded) : 0m;
            if (rounding != 0m)
            {
                Add(lines, await accounts.RoundingAsync(cancellationToken).ConfigureAwait(false), -rounding, "POS refund rounding");
            }
        }
    }

    private async Task ReclassifyCoreAsync(PosOrder order, Guid customerId, IReadOnlyList<PosOrderLine> orderLines, CancellationToken cancellationToken)
    {
        var lines = new List<JournalPostingLine>();
        foreach (var group in PosTotals.ByRate(orderLines))
        {
            Add(lines, await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false), group.Net, "POS sale invoiced");
            if (group.Vat != 0m)
            {
                Add(lines, await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false), group.Vat, "POS sale invoiced VAT");
            }
        }

        if (lines.Count == 0)
        {
            return;
        }

        Add(lines, await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false), -orderLines.Sum(l => l.LineTotalGross), "POS sale invoiced", customerId);
        var date = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        _ = await poster.PostAsync(
            new SourcePosting(JournalTypes.PosSessionSource, order.Id, date, "POS invoice of sale " + order.OrderNumber, lines, order.OrderNumber, SourcePosting.NewEntryNumber("POS")),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task DrawerAsync(List<JournalPostingLine> lines, PosShiftData data, decimal cashDifference, CancellationToken cancellationToken)
    {
        // Refunds are booked with their returns.
        foreach (var group in data.Movements.Where(m => !string.Equals(m.Type, PosCashMovementTypes.CashRefund, StringComparison.Ordinal)).GroupBy(m => m.Type, StringComparer.Ordinal))
        {
            var cash = await accounts.CashAsync(cancellationToken).ConfigureAwait(false);
            var clearing = await AssetAsync("1092", "POS cash movements clearing (Movimenti di cassa)", cancellationToken).ConfigureAwait(false);
            var amount = group.Sum(m => m.Amount) * (string.Equals(group.Key, PosCashMovementTypes.CashIn, StringComparison.Ordinal) ? 1m : -1m);
            Add(lines, cash, amount, "POS " + group.Key);
            Add(lines, clearing, -amount, "POS " + group.Key);
        }

        if (cashDifference != 0m)
        {
            var cash = await accounts.CashAsync(cancellationToken).ConfigureAwait(false);
            var overShort = await accounts.ByCodeAsync("6890", "Cash over/short (Abbuoni e differenze di cassa)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            Add(lines, cash, cashDifference, "POS cash difference");
            Add(lines, overShort, -cashDifference, "POS cash difference");
        }
    }

    private async Task<Guid?> PostCoreAsync(PosSession session, PosShiftData data, decimal cashDifference, string reportNumber, CancellationToken cancellationToken)
    {
        var lines = new List<JournalPostingLine>();
        await SalesAsync(lines, data, cancellationToken).ConfigureAwait(false);
        await DrawerAsync(lines, data, cashDifference, cancellationToken).ConfigureAwait(false);
        await ReturnsAsync(lines, session.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            return null;
        }

        var date = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.PosSessionSource, session.Id, date, "POS closure " + reportNumber, lines, reportNumber, SourcePosting.NewEntryNumber("POS")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
