// <copyright file="RecordLegacyQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="RecordLegacyQuoteCommand"/> (Laravel "RfqService::recordQuote").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="rfqLines">The RFQ line repository.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidLines">The bid line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RecordLegacyQuoteCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqLine> rfqLines,
    IRepository<RfqInvitation> invitations,
    IRepository<RfqBid> bids,
    IRepository<RfqBidLine> bidLines,
    ITenantProvider tenants)
    : IRequestHandler<RecordLegacyQuoteCommand, RfqLegacyQuoteDto>
{
    private const decimal DefaultTaxRate = 22m;
    private const int DefaultPaymentTermsDays = 30;

    /// <inheritdoc/>
    public Task<RfqLegacyQuoteDto> Handle(RecordLegacyQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string LineKey(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".rfq_line_id";

    private static RfqLegacyQuoteLineDto Present(RfqBidLine line) => new(
        line.Id,
        line.RfqLineId,
        ProcurementDecimal.Text(line.Quantity, 4),
        ProcurementDecimal.Text(line.UnitPrice, 4),
        ProcurementDecimal.Text(line.TaxRate, 2),
        ProcurementDecimal.Text(line.LineTotal, 2),
        line.LeadTimeDays);

    private static RfqLegacyQuoteDto Present(RfqBid bid, IEnumerable<RfqBidLine> lines) => new(
        bid.Id,
        bid.RfqId,
        bid.SupplierId,
        bid.QuoteReference,
        bid.QuoteDate,
        bid.ValidUntil,
        bid.Currency,
        bid.LeadTimeDays,
        bid.Status,
        ProcurementDecimal.Text(bid.TotalAmount, 2),
        [.. lines.Select(Present)]);

    private async Task<RfqLegacyQuoteDto> HandleCoreAsync(RecordLegacyQuoteCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!StatusMatch.In(rfq.Status, RfqStatuses.Issued, RfqStatuses.Published, RfqStatuses.BiddingOpen))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} does not allow this operation.");
        }

        var supplierId = request.SupplierId ?? Guid.Empty;
        var invitation = (await invitations.ListAsync(i => i.RfqId == rfq.Id && i.SupplierId == supplierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ProcurementErrors.RuleViolation("supplier_id", "The supplier was not invited to this RFQ.");
        if (await bids.AnyAsync(b => b.RfqId == rfq.Id && b.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("supplier_id", "The supplier already quoted on this RFQ.");
        }

        var quoteDate = request.QuoteDate ?? workspace.Today;
        if (quoteDate > rfq.ResponseDeadline)
        {
            throw ProcurementErrors.RuleViolation("quote_date", "The quote arrived after the response deadline.");
        }

        var known = (await rfqLines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var bid = new RfqBid(rfq.Id, supplierId, invitation.Id);
        bid.AssignTenant(tenants.TenantId);
        bid.Revise(new RfqBidHeader(
            ProcurementInputs.Text(request.QuoteReference),
            quoteDate,
            request.ValidUntil,
            rfq.Currency,
            1m,
            DefaultPaymentTermsDays,
            Incoterms: null,
            ShippingCost: 0m,
            CustomsDutyPercent: 0m,
            InsuranceCost: 0m,
            OtherLandedCharges: 0m,
            request.LeadTimeDays,
            InvitationStatuses.BidReceived,
            ProcurementInputs.Text(request.Notes),
            IpAddress: null,
            UserAgent: null,
            SubmittedAt: null));
        await bids.AddAsync(bid, cancellationToken).ConfigureAwait(false);
        var written = new List<RfqBidLine>();
        var total = 0m;
        for (var index = 0; index < request.Lines.Count; index++)
        {
            var input = request.Lines[index];
            var rfqLine = known.GetValueOrDefault(input.RfqLineId)
                ?? throw ProcurementErrors.RuleViolation(LineKey(index), $"Quote line {(index + 1).ToString(CultureInfo.InvariantCulture)} names a line of another RFQ.");
            var quantity = ProcurementDecimal.Round(input.Quantity ?? rfqLine.Quantity, 4);
            var unitPrice = ProcurementDecimal.Round(input.UnitPrice ?? 0m, 4);
            var lineTotal = ProcurementDecimal.Round(quantity * unitPrice);
            total += lineTotal;
            var line = new RfqBidLine(bid.Id, rfqLine.Id, isNoBid: false, quantity, unitPrice, discountPercent: 0m);
            line.AssignTenant(tenants.TenantId);
            line.SetPricing(unitPrice, lineTotal, ProcurementDecimal.Round(input.TaxRate ?? DefaultTaxRate), input.LeadTimeDays ?? request.LeadTimeDays, promised: null, notes: null);
            await bidLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
        }

        bid.SetTotals(total, total, 0m, total);
        invitation.MarkResponded(workspace.UtcNow);
        invitations.Update(invitation);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier_id"] = supplierId, ["total_amount"] = total };
        await workspace.RecordAsync(rfq, "quote_recorded", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return Present(bid, written);
    }
}
