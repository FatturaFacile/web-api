// <copyright file="RfqBidWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs.Scoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Stores the bid of a supplier: the header, one line per RFQ line quoted or declined, the quote document and the totals
/// (Laravel "SubmitExternalSupplierBidHandler").
/// </summary>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
/// <param name="exchangeRates">The exchange rate resolver.</param>
/// <param name="storage">The file storage.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqBidWriter(
    IRepository<RfqLine> lines,
    IRepository<RfqBid> bids,
    IRepository<RfqBidLine> bidLines,
    ExchangeRateResolver exchangeRates,
    RfqFileStorage storage,
    ITenantProvider tenants)
{
    private const decimal DefaultTaxRate = 22m;
    private const int DefaultPaymentTermsDays = 30;
    private const decimal Hundred = 100m;

    /// <summary>
    /// Loads what a bid is checked and stored against: the lines of the RFQ and the bid the supplier already has.
    /// </summary>
    /// <param name="session">The authenticated portal session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the existing bid.</returns>
    public Task<RfqBidTarget> LoadAsync(RfqPortalSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return LoadCoreAsync(session, cancellationToken);
    }

    /// <summary>
    /// Stores the bid.
    /// </summary>
    /// <param name="session">The authenticated portal session.</param>
    /// <param name="command">The bid.</param>
    /// <param name="rfqLines">The lines of the RFQ.</param>
    /// <param name="existing">The bid the supplier already has, if any.</param>
    /// <param name="now">The current instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored bid.</returns>
    public Task<RfqBid> WriteAsync(RfqPortalSession session, SubmitRfqBidCommand command, IReadOnlyList<RfqLine> rfqLines, RfqBid? existing, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(rfqLines);
        return WriteCoreAsync(session, command, rfqLines, existing, now, cancellationToken);
    }

    private static int? MaxLeadTime(SubmitRfqBidCommand command) =>
        command.Lines.Where(l => !l.IsNoBid && l.LeadTimeDays is not null).Max(l => (int?)Math.Max(0, l.LeadTimeDays!.Value));

    private static string StatusOf(SubmitRfqBidCommand command, RfqBid? existing) => (command.IsFinal, existing) switch
    {
        (false, _) => InvitationStatuses.BidDraft,
        (true, { } bid) when InvitationStatuses.IsEvaluatableBid(bid.Status) => InvitationStatuses.BidRevised,
        _ => InvitationStatuses.BidSubmittedStatus,
    };

    private static RfqBidLine LineOf(Guid bidId, RfqLine rfqLine, RfqBidLineInput input, Guid? tenantId)
    {
        var quantity = ProcurementDecimal.Round(input.QuotedQuantity ?? rfqLine.Quantity, 4);
        var unitPrice = input.IsNoBid ? 0m : ProcurementDecimal.Round(input.UnitPrice ?? 0m, 4);
        var discount = input.IsNoBid ? 0m : ProcurementDecimal.Round(input.DiscountPercent ?? 0m);
        var net = input.IsNoBid ? 0m : ProcurementDecimal.Round(unitPrice * (1m - (discount / Hundred)), 4);
        var total = input.IsNoBid ? 0m : ProcurementDecimal.Round(net * quantity, 4);
        var line = new RfqBidLine(bidId, rfqLine.Id, input.IsNoBid, quantity, unitPrice, discount);
        line.AssignTenant(tenantId);
        line.SetPricing(
            net,
            total,
            ProcurementDecimal.Round(input.TaxRate ?? DefaultTaxRate),
            Math.Max(0, input.LeadTimeDays ?? 0),
            input.PromisedDeliveryDate,
            ProcurementInputs.Text(input.SupplierNotes));
        line.SetMinimumOrder(input.IsNoBid || input.MinimumOrderQuantity is not { } minimum ? null : ProcurementDecimal.Round(minimum, 4));
        return line;
    }

    private async Task<RfqBidTarget> LoadCoreAsync(RfqPortalSession session, CancellationToken cancellationToken)
    {
        var rfqLines = await lines.ListAsync(l => l.RfqId == session.Rfq.Id, cancellationToken).ConfigureAwait(false);
        var existing = (await bids.ListAsync(b => b.RfqId == session.Rfq.Id && b.SupplierId == session.Invitation.SupplierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new RfqBidTarget(rfqLines, existing);
    }

    private async Task<RfqBid> WriteCoreAsync(RfqPortalSession session, SubmitRfqBidCommand command, IReadOnlyList<RfqLine> rfqLines, RfqBid? existing, DateTime now, CancellationToken cancellationToken)
    {
        var rfq = session.Rfq;
        var currency = (ProcurementInputs.Text(command.Currency) ?? rfq.Currency).ToUpperInvariant();
        var rate = command.ExchangeRateToRfq is > 0m
            ? ProcurementDecimal.Round(command.ExchangeRateToRfq.Value, 6)
            : await exchangeRates.ResolveAsync(currency, rfq.Currency, cancellationToken).ConfigureAwait(false);
        var bid = existing ?? new RfqBid(rfq.Id, session.Invitation.SupplierId, session.Invitation.Id);
        bid.Revise(new RfqBidHeader(
            ProcurementInputs.Text(command.QuoteReference),
            DateOnly.FromDateTime(now),
            command.ValidUntil,
            currency,
            rate,
            Math.Max(0, command.PaymentTermsDays ?? DefaultPaymentTermsDays),
            ProcurementInputs.Text(command.Incoterms),
            ProcurementDecimal.Round(command.ShippingCost ?? 0m, 4),
            ProcurementDecimal.Round(command.CustomsDutyPercent ?? 0m, 4),
            ProcurementDecimal.Round(command.InsuranceCost ?? 0m, 4),
            ProcurementDecimal.Round(command.OtherLandedCharges ?? 0m, 4),
            MaxLeadTime(command),
            StatusOf(command, existing),
            ProcurementInputs.Text(command.GeneralNotes),
            command.IpAddress,
            command.UserAgent,
            command.IsFinal ? now : null));
        if (existing is null)
        {
            bid.AssignTenant(tenants.TenantId);
            await bids.AddAsync(bid, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await DropLinesAsync(bid, cancellationToken).ConfigureAwait(false);
        }

        if (command.QuoteAttachment is { } file)
        {
            var stored = await storage.SaveAsync(RfqFileStorage.DirectoryOf(tenants.TenantId, rfq.Id, bid.Id), file, cancellationToken).ConfigureAwait(false);
            bid.AttachQuote(stored.FileName, stored.Path, stored.Sha256);
        }

        var written = await AddLinesAsync(bid, command, rfqLines, cancellationToken).ConfigureAwait(false);
        var net = written.Sum(l => l.LineTotalNet);
        var costs = BidCostCalculator.Calculate(RfqScoring.InputOf(bid, written, ratingScore: 0m), net);
        bid.SetTotals(costs.NetAmount, costs.LandedCost, costs.FinancingCost, costs.TotalCostOfOwnership);
        if (existing is not null)
        {
            bids.Update(bid);
        }

        return bid;
    }

    private async Task DropLinesAsync(RfqBid bid, CancellationToken cancellationToken)
    {
        foreach (var old in await bidLines.ListAsync(l => l.SupplierQuoteId == bid.Id, cancellationToken).ConfigureAwait(false))
        {
            bidLines.Remove(old);
        }
    }

    private async Task<List<RfqBidLine>> AddLinesAsync(RfqBid bid, SubmitRfqBidCommand command, IReadOnlyList<RfqLine> rfqLines, CancellationToken cancellationToken)
    {
        var known = rfqLines.ToDictionary(l => l.Id);
        var written = new List<RfqBidLine>();
        foreach (var input in command.Lines)
        {
            var line = LineOf(bid.Id, known[input.RfqLineId], input, tenants.TenantId);
            await bidLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
        }

        return written;
    }
}
