// <copyright file="SupplierRfqResponseHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What the invited suppliers answered, for the buyers (Laravel "RfqResponseService").</summary>
/// <param name="records">The requests and bids.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="risks">The risk flags.</param>
/// <param name="context">The clock.</param>
public sealed class SupplierRfqResponseHandlers(
    SupplierRfqRecords records,
    IRepository<Supplier> suppliers,
    IRepository<SupplierRiskProfile> risks,
    SupplierPortalContext context)
    : IRequestHandler<ListSupplierRfqResponsesQuery, IReadOnlyList<SupplierRfqSummaryDto>>,
      IRequestHandler<GetSupplierRfqComparisonQuery, SupplierRfqComparisonDto>
{
    private const int MaxRows = 200;

    private static readonly string[] Listed =
    [
        RfqStatuses.Issued, RfqStatuses.Published, RfqStatuses.BiddingOpen, RfqStatuses.UnderEvaluation, RfqStatuses.Awarded, RfqStatuses.Cancelled, RfqStatuses.Expired,
    ];

    private static readonly string[] Responded =
    [
        InvitationStatuses.Responded, InvitationStatuses.BidSubmitted, InvitationStatuses.AwardedFull, InvitationStatuses.AwardedPartial, InvitationStatuses.NotAwarded,
    ];

    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierRfqSummaryDto>> Handle(ListSupplierRfqResponsesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierRfqSummaryDto>> ListAsync(ListSupplierRfqResponsesQuery request, CancellationToken cancellationToken)
    {
        var statuses = string.IsNullOrWhiteSpace(request.Status) ? Listed : [request.Status];
        var rfqs = (await records.Rfqs.ListAsync(r => statuses.Contains(r.Status), cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.ResponseDeadline)
            .Take(MaxRows)
            .ToList();
        var ids = rfqs.ConvertAll(r => r.Id);
        var invitations = (await records.Invitations.ListAsync(i => ids.Contains(i.RfqId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.RfqId);
        return
        [
            .. rfqs.Select(r => new SupplierRfqSummaryDto(
                r.Id,
                r.RfqNumber,
                r.Title,
                r.Status,
                r.ResponseDeadline,
                IsOpen(r),
                r.Currency,
                invitations[r.Id].Count(),
                invitations[r.Id].Count(i => Responded.Contains(i.Status, StringComparer.Ordinal)),
                invitations[r.Id].Count(i => string.Equals(i.Status, InvitationStatuses.Declined, StringComparison.Ordinal)))),
        ];
    }

    /// <inheritdoc/>
    public Task<SupplierRfqComparisonDto> Handle(GetSupplierRfqComparisonQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CompareAsync(request, cancellationToken);
    }

    private async Task<SupplierRfqComparisonDto> CompareAsync(GetSupplierRfqComparisonQuery request, CancellationToken cancellationToken)
    {
        var rfq = await records.Rfqs.GetByIdAsync(request.RfqId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("rfq");
        var rfqId = rfq.Id;
        var lines = await records.Lines.ListAsync(l => l.RfqId == rfqId, cancellationToken).ConfigureAwait(false);
        var invitations = await records.Invitations.ListAsync(i => i.RfqId == rfqId, cancellationToken).ConfigureAwait(false);

        // Drafts stay with their author, and sealed bids stay closed until the deadline.
        IReadOnlyList<RfqBid> bids = rfq.IsSealedAt(context.Now)
            ? []
            : [.. (await records.Bids.ListAsync(b => b.RfqId == rfqId, cancellationToken).ConfigureAwait(false)).Where(b => InvitationStatuses.IsEvaluatableBid(b.Status))];
        var bidIds = bids.Select(b => b.Id).ToList();
        var bidLines = bidIds.Count == 0
            ? []
            : await records.BidLines.ListAsync(l => bidIds.Contains(l.SupplierQuoteId), cancellationToken).ConfigureAwait(false);
        var linesByBid = bidLines.Where(l => !l.IsNoBid).GroupBy(l => l.SupplierQuoteId).ToDictionary(g => g.Key, g => (IReadOnlyList<RfqBidLine>)[.. g]);
        var supplierIds = invitations.Select(i => i.SupplierId).Concat(bids.Select(b => b.SupplierId)).Distinct().ToList();
        var names = (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var levels = (await risks.ListAsync(p => supplierIds.Contains(p.SupplierId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.SupplierId)
            .ToDictionary(g => g.Key, g => g.First().Level);
        string Risk(Guid supplierId) => levels.GetValueOrDefault(supplierId, "none");

        var comparison = RfqLegacyComparisonBuilder.Build(rfq, lines, bids, linesByBid, names);
        List<IReadOnlyDictionary<string, object?>> quotes =
        [
            .. ((IEnumerable<Dictionary<string, object?>>)comparison["quotes"]!).Select(q => new Dictionary<string, object?>(q, StringComparer.Ordinal) { ["risk_level"] = Risk((Guid)q["supplier_id"]!) }),
        ];
        var recommended = quotes.FirstOrDefault(q => (bool)q["covers_all_lines"]! && q["risk_level"] is not ("high" or "critical"));
        IReadOnlyList<SupplierRfqInvitationDto> invited =
        [
            .. invitations.Select(i =>
            {
                var supplier = names.GetValueOrDefault(i.SupplierId);
                var status = AnswerOf(i.Status);
                return new SupplierRfqInvitationDto(i.SupplierId, supplier?.CompanyName, supplier?.QualificationStatus, Risk(i.SupplierId), status, i.InvitedAt, i.RespondedAt ?? i.SubmittedAt);
            }),
        ];
        return new(
            new SupplierRfqHeaderDto(rfq.Id, rfq.RfqNumber, rfq.Title, rfq.Status, rfq.ResponseDeadline, IsOpen(rfq), rfq.Currency),
            comparison["lines"],
            quotes,
            invited,
            recommended is null ? null : (Guid)recommended["quote_id"]!,
            rfq.AwardedQuoteId);
    }

    private static string AnswerOf(string status)
    {
        if (string.Equals(status, InvitationStatuses.Declined, StringComparison.Ordinal))
        {
            return InvitationStatuses.Declined;
        }

        return Responded.Contains(status, StringComparer.Ordinal) ? InvitationStatuses.Responded : InvitationStatuses.Invited;
    }

    private bool IsOpen(Rfq rfq) => RfqStatuses.IsOpenForBidding(rfq.Status) && context.Now <= rfq.EffectiveDeadline();
}
