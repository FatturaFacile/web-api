// <copyright file="RmaSettlementPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Computes the financial settlement of an inspected return (Laravel "SettlementPlanner"): per line the refundable quantity (the received
/// one), the value at the price the customer paid, the restocking fee (only on commercial returns, never when the seller is at fault), the
/// net refund, the VAT (none when Art. 26 DPR 633/72 blocks the variation) and the proportional commission clawback.
/// </summary>
/// <param name="fiscal">The fiscal advice resolver.</param>
/// <param name="invoiceItems">The lines of the invoices.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
/// <param name="commissions">The commission entries.</param>
public sealed class RmaSettlementPlanner(
    RmaFiscalAdviceResolver fiscal,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesOrderItem> orderItems,
    IRepository<CommissionEntry> commissions)
{
    /// <summary>
    /// Plans the settlement of a return.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="lines">The lines of the return.</param>
    /// <param name="resolutions">The decisions of the caller; a line without one keeps the resolution it already has.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<RmaSettlementPlanDto> PlanAsync(RmaAuthorization rma, IReadOnlyList<RmaAuthorizationLine> lines, IReadOnlyList<RmaSettlementLineInput> resolutions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(resolutions);
        return PlanCoreAsync(rma, lines, resolutions, cancellationToken);
    }

    private static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static Dictionary<Guid, RmaSettlementLineInput> ReadInputs(IReadOnlyList<RmaSettlementLineInput> resolutions, IReadOnlyList<RmaAuthorizationLine> lines)
    {
        var inputs = new Dictionary<Guid, RmaSettlementLineInput>();
        foreach (var input in resolutions)
        {
            var id = input.LineId.Value!.Value;
            if (lines.All(l => l.Id != id))
            {
                throw RmaEngineErrors.ForeignSettlementLine();
            }

            inputs[id] = input;
        }

        return inputs;
    }

    private static Decided Decide(RmaAuthorizationLine line, RmaSettlementLineInput? input)
    {
        var quantity = Math.Min(line.ReceivedQty, line.ApprovedQty);
        var resolution = quantity <= 0m
            ? RmaEngineResolutions.RejectNoRefund
            : input?.FinancialResolution.Value ?? line.FinancialResolution ?? throw RmaEngineErrors.ResolutionMissing(line.Description);
        var commercial = RmaEngineReasons.IsCommercial(line.ReturnReasonCode);
        var reverses = RmaEngineResolutions.ReversesRevenue(resolution);
        var percent = 0m;
        if (commercial && reverses)
        {
            percent = Cents(input?.RestockingFeePercent.Value ?? line.RestockingFeePercent);
            if (percent is < 0m or > 100m)
            {
                throw RmaEngineErrors.FeeOutOfRange(line.Description);
            }
        }

        var baseAmount = reverses ? Cents(quantity * line.UnitPrice) : 0m;
        var fee = Cents(baseAmount * percent / 100m);
        return new Decided(line, RmaRounding.Fourth(quantity), resolution, commercial, percent, baseAmount, fee, baseAmount - fee, input?.ReplacementProductId.Value ?? line.ReplacementProductId ?? line.ProductId);
    }

    private async Task<RmaSettlementPlanDto> PlanCoreAsync(RmaAuthorization rma, IReadOnlyList<RmaAuthorizationLine> lines, IReadOnlyList<RmaSettlementLineInput> resolutions, CancellationToken cancellationToken)
    {
        if (!string.Equals(rma.Status, RmaEngineStatuses.Inspected, StringComparison.Ordinal))
        {
            throw RmaEngineErrors.NotInspected();
        }

        var inputs = ReadInputs(resolutions, lines);
        var decided = lines.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Select(l => Decide(l, inputs.GetValueOrDefault(l.Id))).ToList();
        var hasCommercialCredit = decided.Exists(d => string.Equals(d.Resolution, RmaEngineResolutions.CreditNoteRefund, StringComparison.Ordinal) && d.Commercial);
        var advice = await fiscal.ResolveAsync(rma, hasCommercialCredit, cancellationToken).ConfigureAwait(false);
        var needsCreditNote = decided.Exists(d => string.Equals(d.Resolution, RmaEngineResolutions.CreditNoteRefund, StringComparison.Ordinal));
        if (needsCreditNote && string.Equals(advice.DocumentType, RmaFiscalAdvice.DocumentNone, StringComparison.Ordinal))
        {
            throw RmaEngineErrors.InvoiceRequired();
        }

        var rows = new List<RmaSettlementLineDto>();
        var baseTotal = 0m;
        var feeTotal = 0m;
        var netTotal = 0m;
        var vatTotal = 0m;
        var grossTotal = 0m;
        var creditGross = 0m;
        var storeGross = 0m;
        var revenueBase = 0m;
        foreach (var d in decided)
        {
            var blocked = advice.Natura is not null && string.Equals(d.Resolution, RmaEngineResolutions.CreditNoteRefund, StringComparison.Ordinal) && d.Commercial;
            var rate = blocked ? 0m : Cents(d.Line.TaxRate);
            var vat = Cents(d.Net * rate / 100m);
            var gross = d.Net + vat;
            creditGross += string.Equals(d.Resolution, RmaEngineResolutions.CreditNoteRefund, StringComparison.Ordinal) ? gross : 0m;
            storeGross += string.Equals(d.Resolution, RmaEngineResolutions.StoreCreditGiftCard, StringComparison.Ordinal) ? gross : 0m;
            revenueBase += RmaEngineResolutions.ReversesRevenue(d.Resolution) ? d.Base : 0m;
            baseTotal += d.Base;
            feeTotal += d.Fee;
            netTotal += d.Net;
            vatTotal += vat;
            grossTotal += gross;
            rows.Add(new RmaSettlementLineDto(d.Line.Id, d.Line.ProductId, d.Line.Description, d.Quantity, d.Resolution, d.Percent, d.Fee, d.Base, d.Net, rate, vat, Cents(gross), blocked ? advice.Natura : null, d.Replacement));
        }

        var totals = new RmaSettlementTotalsDto(Cents(baseTotal), Cents(feeTotal), Cents(netTotal), Cents(vatTotal), Cents(grossTotal), Cents(creditGross), Cents(storeGross), Cents(revenueBase));
        return new RmaSettlementPlanDto(rows, totals, advice, await ClawbacksAsync(rma, revenueBase, cancellationToken).ConfigureAwait(false));
    }

    private async Task<RmaClawbackDto> ClawbacksAsync(RmaAuthorization rma, decimal revenueBase, CancellationToken cancellationToken)
    {
        var original = 0m;
        if (rma.OriginalSalesInvoiceId is { } invoiceId)
        {
            original = (await invoiceItems.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false)).Sum(i => i.Quantity * i.UnitPrice);
        }
        else if (rma.OriginalSalesOrderId is { } orderId)
        {
            original = (await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false)).Sum(i => i.Quantity * i.UnitPrice);
        }

        var ratio = original > 0m ? Math.Round(Math.Min(1m, revenueBase / original), 4, MidpointRounding.AwayFromZero) : 0m;
        var entries = rma.OriginalSalesInvoiceId is { } id
            ? (await commissions.ListAsync(e => e.InvoiceId == id, cancellationToken).ConfigureAwait(false)).Count
            : 0;
        return new RmaClawbackDto(ratio, entries, LoyaltyPoints: 0);
    }

    private sealed record Decided(RmaAuthorizationLine Line, decimal Quantity, string Resolution, bool Commercial, decimal Percent, decimal Base, decimal Fee, decimal Net, Guid Replacement);
}
