// <copyright file="RfqPortalViewer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the bidding portal view of an invitation (Laravel "GetExternalRfqPortalHandler").
/// </summary>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="suppliers">The supplier repository.</param>
/// <param name="recipients">The recipient resolver.</param>
/// <param name="bidAssembler">The bid assembler.</param>
/// <param name="context">The caller and the clock.</param>
public sealed class RfqPortalViewer(
    IRepository<RfqLine> lines,
    IRepository<RfqAttachment> attachments,
    IRepository<RfqBid> bids,
    IRepository<Supplier> suppliers,
    RfqRecipientResolver recipients,
    RfqBidAssembler bidAssembler,
    RfqCallContext context)
{
    /// <summary>
    /// Presents the view.
    /// </summary>
    /// <param name="session">The authenticated portal session.</param>
    /// <param name="requestedLocale">The language the supplier asked for, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<RfqPortalDto> PresentAsync(RfqPortalSession session, string? requestedLocale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return PresentCoreAsync(session, requestedLocale, cancellationToken);
    }

    private static RfqPortalLineDto MapLine(RfqLine line) => new(
        line.Id,
        line.LineNumber,
        line.CustomItemCode ?? line.InternalSku,
        line.Description,
        line.TechnicalSpecifications,
        ProcurementDecimal.Text(line.Quantity, 4),
        line.Uom,
        line.RequiredByDate);

    private static RfqPortalAttachmentDto MapAttachment(RfqAttachment attachment) =>
        new(attachment.Id, attachment.FileName, attachment.MimeType, attachment.FileSizeBytes);

    private async Task<RfqPortalDto> PresentCoreAsync(RfqPortalSession session, string? requestedLocale, CancellationToken cancellationToken)
    {
        var rfq = session.Rfq;
        var invitation = session.Invitation;
        var supplier = await suppliers.GetByIdAsync(invitation.SupplierId, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        var visible = await attachments.ListAsync(a => a.RfqId == rfq.Id && a.IsVisibleToSuppliers, cancellationToken).ConfigureAwait(false);
        var bid = (await bids.ListAsync(b => b.RfqId == rfq.Id && b.SupplierId == invitation.SupplierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var recipient = supplier is null ? null : await recipients.ResolveAsync(supplier, cancellationToken).ConfigureAwait(false);
        var isOpen = RfqStatuses.IsOpenForBidding(rfq.Status) && context.UtcNow <= rfq.EffectiveDeadline();
        var view = new RfqPortalRfqDto(
            rfq.Id,
            rfq.RfqNumber,
            rfq.Title,
            rfq.Description,
            rfq.Status,
            string.IsNullOrEmpty(rfq.Currency) ? "EUR" : rfq.Currency.ToUpperInvariant(),
            rfq.Incoterms,
            rfq.EffectiveDeadline(),
            rfq.ExpectedDeliveryDate,
            rfq.SealedBidding,
            [.. rows.OrderBy(l => l.LineNumber).Select(MapLine)],
            [.. visible.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(MapAttachment)]);
        var tenant = session.Tenant;
        return new RfqPortalDto(
            view,
            new RfqPortalBuyerDto(string.IsNullOrWhiteSpace(tenant.LegalName) ? tenant.Name : tenant.LegalName, tenant.Country, tenant.VatNumber),
            new RfqPortalInvitationDto(
                invitation.Id,
                invitation.SupplierId,
                supplier?.CompanyName,
                invitation.Status,
                invitation.TokenExpiresAt,
                invitation.FirstViewedAt,
                invitation.SubmittedAt,
                invitation.DeclinedReason),
            bid is null ? null : await bidAssembler.PresentAsync(bid, cancellationToken).ConfigureAwait(false),
            ProcurementInputs.Text(requestedLocale) ?? recipient?.Locale ?? "en",
            isOpen,
            isOpen && InvitationStatuses.CanSubmitBid(invitation.Status));
    }
}
