// <copyright file="RfqAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the RFQ resource (Laravel "RfqResource") with the parts an endpoint asks for.
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="orders">The purchase order repository.</param>
/// <param name="bids">The bid assembler.</param>
/// <param name="lookups">The lookups.</param>
/// <param name="clock">The clock.</param>
public sealed class RfqAssembler(
    IRepository<RfqLine> lines,
    IRepository<RfqAttachment> attachments,
    IRepository<RfqInvitation> invitations,
    IRepository<PurchaseOrder> orders,
    RfqBidAssembler bids,
    RfqLookups lookups,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Maps a line.
    /// </summary>
    /// <param name="line">The RFQ line.</param>
    /// <param name="awardedSupplierName">The name of the awarded supplier.</param>
    /// <param name="orderNumber">The number of the generated purchase order.</param>
    /// <returns>The resource.</returns>
    public static RfqLineDto MapLine(RfqLine line, string? awardedSupplierName, string? orderNumber)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new RfqLineDto(
            line.Id,
            line.RfqId,
            line.LineNumber,
            line.PurchaseRequisitionLineId,
            line.PurchaseRequisitionLineId,
            line.ItemId,
            line.CustomItemCode,
            line.InternalSku ?? line.CustomItemCode,
            line.Description,
            line.TechnicalSpecifications,
            ProcurementDecimal.Text(line.Quantity, 4),
            line.Uom,
            line.Uom,
            ProcurementDecimal.Text(line.TargetUnitPrice, 4),
            line.RequiredByDate,
            line.RequiredByDate,
            line.AwardedSupplierId,
            awardedSupplierName,
            line.AwardedBidLineId,
            line.GeneratedPurchaseOrderId,
            orderNumber);
    }

    /// <summary>
    /// Maps an attachment.
    /// </summary>
    /// <param name="attachment">The attachment.</param>
    /// <returns>The resource.</returns>
    public static RfqAttachmentDto MapAttachment(RfqAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        return new RfqAttachmentDto(attachment.Id, attachment.RfqId, attachment.FileName, attachment.MimeType, attachment.FileSizeBytes, attachment.Sha256Hash, attachment.IsVisibleToSuppliers, attachment.CreatedAt);
    }

    /// <summary>
    /// Maps an invitation.
    /// </summary>
    /// <param name="invitation">The invitation.</param>
    /// <param name="supplier">The invited supplier.</param>
    /// <returns>The resource.</returns>
    public static RfqInvitationDto MapInvitation(RfqInvitation invitation, Supplier? supplier)
    {
        ArgumentNullException.ThrowIfNull(invitation);
        return new RfqInvitationDto(
            invitation.Id,
            invitation.RfqId,
            invitation.SupplierId,
            supplier?.CompanyName,
            supplier?.SupplierCode,
            supplier?.Rating,
            invitation.Status,
            invitation.TokenExpiresAt,
            invitation.InvitedAt,
            invitation.FirstViewedAt,
            invitation.SubmittedAt,
            invitation.RespondedAt,
            invitation.DeclinedReason,
            invitation.NotifiedOutcomeAt);
    }

    /// <summary>
    /// Maps one RFQ.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="include">The parts to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<RfqDto> AssembleAsync(Rfq rfq, RfqInclude include, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        return AssembleOneAsync(rfq, include, cancellationToken);
    }

    /// <summary>
    /// Maps several RFQs, loading the related records once for all of them.
    /// </summary>
    /// <param name="rfqs">The RFQs.</param>
    /// <param name="include">The parts to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources, in the order of <paramref name="rfqs"/>.</returns>
    public Task<IReadOnlyList<RfqDto>> AssembleManyAsync(IReadOnlyList<Rfq> rfqs, RfqInclude include, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfqs);
        return AssembleManyCoreAsync(rfqs, include, cancellationToken);
    }

    private static IReadOnlyList<RfqInvitationDto> InvitationDtos(IEnumerable<RfqInvitation> rows, IReadOnlyDictionary<Guid, Supplier> suppliers) =>
        [.. rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).Select(i => MapInvitation(i, suppliers.GetValueOrDefault(i.SupplierId)))];

    private static IReadOnlyList<RfqAttachmentDto> AttachmentDtos(IEnumerable<RfqAttachment> rows) =>
        [.. rows.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(MapAttachment)];

    private static IReadOnlyList<RfqLineDto> LineDtos(IEnumerable<RfqLine> rows, IReadOnlyDictionary<Guid, Supplier> suppliers, Dictionary<Guid, string> numbers) =>
        [.. rows.OrderBy(l => l.LineNumber).Select(l => MapLine(l, NameOf(suppliers, l.AwardedSupplierId), l.GeneratedPurchaseOrderId is { } orderId ? numbers.GetValueOrDefault(orderId) : null))];

    private static string? NameOf(IReadOnlyDictionary<Guid, Supplier> suppliers, Guid? supplierId) =>
        supplierId is { } id ? suppliers.GetValueOrDefault(id)?.CompanyName : null;

    private static RfqDto Map(Rfq rfq, bool sealedNow, RfqParts parts)
    {
        var id = rfq.Id;
        var invitationDtos = parts.Invitations?.GetValueOrDefault(id, []);
        var bidDtos = parts.Bids?.GetValueOrDefault(id, []);
        return new RfqDto(
            id,
            rfq.RfqNumber,
            rfq.Title,
            rfq.Description,
            rfq.Status,
            rfq.PurchaseRequisitionId,
            rfq.IssueDate,
            rfq.ResponseDeadline,
            rfq.EffectiveDeadline(),
            rfq.ExpectedDeliveryDate,
            rfq.Currency,
            string.IsNullOrEmpty(rfq.Currency) ? "EUR" : rfq.Currency.ToUpperInvariant(),
            rfq.Incoterms,
            rfq.Weights().ToMap(),
            rfq.SealedBidding,
            sealedNow,
            rfq.BuyerUserId,
            rfq.BuyerUserId is { } buyer && parts.Buyers is not null ? parts.Buyers.GetValueOrDefault(buyer) : null,
            rfq.CostCenterId,
            rfq.AwardMode,
            rfq.AwardedSupplierId,
            rfq.AwardedQuoteId,
            rfq.PurchaseOrderId,
            rfq.AwardedAt,
            rfq.AwardedByUserId,
            rfq.Notes,
            parts.LineCounts?.GetValueOrDefault(id),
            parts.InvitationCounts?.GetValueOrDefault(id),
            parts.BidCounts?.GetValueOrDefault(id) ?? 0,
            parts.Lines?.GetValueOrDefault(id, []),
            parts.Attachments?.GetValueOrDefault(id, []),
            invitationDtos,
            invitationDtos,
            bidDtos,
            bidDtos,
            parts.Links?.GetValueOrDefault(id, []),
            rfq.CreatedAt,
            rfq.UpdatedAt);
    }

    private async Task<RfqDto> AssembleOneAsync(Rfq rfq, RfqInclude include, CancellationToken cancellationToken)
    {
        var all = await AssembleManyCoreAsync([rfq], include, cancellationToken).ConfigureAwait(false);
        return all[0];
    }

    private async Task<IReadOnlyList<RfqDto>> AssembleManyCoreAsync(IReadOnlyList<Rfq> rfqs, RfqInclude include, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var ids = rfqs.Select(r => r.Id).ToList();
        var parts = new RfqParts();
        var needLines = include.HasFlag(RfqInclude.Lines) || include.HasFlag(RfqInclude.Counts);
        var needInvitations = include.HasFlag(RfqInclude.Invitations) || include.HasFlag(RfqInclude.Counts);
        var lineRows = needLines ? await lines.ListAsync(l => ids.Contains(l.RfqId), cancellationToken).ConfigureAwait(false) : [];
        var invitationRows = needInvitations ? await invitations.ListAsync(i => ids.Contains(i.RfqId), cancellationToken).ConfigureAwait(false) : [];
        var supplierIds = invitationRows.Select(i => i.SupplierId).Concat(lineRows.Where(l => l.AwardedSupplierId is not null).Select(l => l.AwardedSupplierId!.Value));
        var suppliers = await lookups.SuppliersAsync(supplierIds, cancellationToken).ConfigureAwait(false);
        if (include.HasFlag(RfqInclude.Lines))
        {
            parts.Lines = await LineDtosAsync(lineRows, suppliers, cancellationToken).ConfigureAwait(false);
        }

        if (include.HasFlag(RfqInclude.Counts))
        {
            parts.LineCounts = ids.ToDictionary(id => id, id => lineRows.Count(l => l.RfqId == id));
            parts.InvitationCounts = ids.ToDictionary(id => id, id => invitationRows.Count(i => i.RfqId == id));
        }

        if (include.HasFlag(RfqInclude.Invitations))
        {
            parts.Invitations = invitationRows
                .GroupBy(i => i.RfqId)
                .ToDictionary(g => g.Key, g => InvitationDtos(g, suppliers));
        }

        await LoadRemainingAsync(parts, rfqs, ids, include, now, cancellationToken).ConfigureAwait(false);
        return [.. rfqs.Select(r => Map(r, r.IsSealedAt(now), parts))];
    }

    private async Task LoadRemainingAsync(RfqParts parts, IReadOnlyList<Rfq> rfqs, List<Guid> ids, RfqInclude include, DateTime now, CancellationToken cancellationToken)
    {
        if (include.HasFlag(RfqInclude.Attachments))
        {
            var rows = await attachments.ListAsync(a => ids.Contains(a.RfqId), cancellationToken).ConfigureAwait(false);
            parts.Attachments = rows
                .GroupBy(a => a.RfqId)
                .ToDictionary(g => g.Key, AttachmentDtos);
        }

        if (include.HasFlag(RfqInclude.Bids))
        {
            parts.Bids = await bids.ByRfqAsync(rfqs, now, cancellationToken).ConfigureAwait(false);
        }

        if (include.HasFlag(RfqInclude.BidCount))
        {
            parts.BidCounts = await bids.CountReceivedAsync(ids, cancellationToken).ConfigureAwait(false);
        }

        if (include.HasFlag(RfqInclude.Links))
        {
            parts.Links = await lookups.LinksAsync(ids, cancellationToken).ConfigureAwait(false);
        }

        if (include.HasFlag(RfqInclude.Buyer))
        {
            parts.Buyers = await lookups.UserNamesAsync(rfqs.Where(r => r.BuyerUserId is not null).Select(r => r.BuyerUserId!.Value), cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<RfqLineDto>>> LineDtosAsync(IReadOnlyList<RfqLine> rows, IReadOnlyDictionary<Guid, Supplier> suppliers, CancellationToken cancellationToken)
    {
        var orderIds = rows.Where(l => l.GeneratedPurchaseOrderId is not null).Select(l => l.GeneratedPurchaseOrderId!.Value).Distinct().ToList();
        var numbers = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.PoNumber ?? o.OrderNumber);
        return rows
            .GroupBy(l => l.RfqId)
            .ToDictionary(g => g.Key, g => LineDtos(g, suppliers, numbers));
    }

    private sealed class RfqParts
    {
        public IReadOnlyDictionary<Guid, IReadOnlyList<RfqLineDto>>? Lines { get; set; }

        public IReadOnlyDictionary<Guid, IReadOnlyList<RfqAttachmentDto>>? Attachments { get; set; }

        public IReadOnlyDictionary<Guid, IReadOnlyList<RfqInvitationDto>>? Invitations { get; set; }

        public IReadOnlyDictionary<Guid, IReadOnlyList<object>>? Bids { get; set; }

        public IReadOnlyDictionary<Guid, IReadOnlyList<RfqSourceLinkDto>>? Links { get; set; }

        public IReadOnlyDictionary<Guid, string>? Buyers { get; set; }

        public IReadOnlyDictionary<Guid, int>? LineCounts { get; set; }

        public IReadOnlyDictionary<Guid, int>? InvitationCounts { get; set; }

        public IReadOnlyDictionary<Guid, int>? BidCounts { get; set; }
    }
}
