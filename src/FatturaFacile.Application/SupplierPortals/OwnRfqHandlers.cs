// <copyright file="OwnRfqHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The requests for quotation of the signed-in supplier.</summary>
/// <param name="desk">Opens the requests.</param>
/// <param name="records">The requests.</param>
/// <param name="submitter">Stores bids.</param>
/// <param name="decliner">Records refusals.</param>
/// <param name="files">The tender documents.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="context">The unit of work.</param>
public sealed class OwnRfqHandlers(
    OwnRfqDesk desk,
    SupplierRfqRecords records,
    RfqBidSubmitter submitter,
    RfqInvitationDecliner decliner,
    RfqFileStorage files,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListOwnRfqsQuery, IReadOnlyList<OwnRfqDto>>,
      IRequestHandler<GetOwnRfqQuery, OwnRfqDetailDto>,
      IRequestHandler<ListOwnRfqAttachmentsQuery, IReadOnlyList<OwnRfqAttachmentDto>>,
      IRequestHandler<DownloadOwnRfqAttachmentQuery, RfqFile>,
      IRequestHandler<SubmitOwnRfqBidCommand, OwnRfqQuoteDto>,
      IRequestHandler<SubmitOwnRfqQuoteCommand, OwnRfqQuoteDto>,
      IRequestHandler<DeclineOwnRfqCommand, bool>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OwnRfqDto>> Handle(ListOwnRfqsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return desk.ListAsync(request.Token, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OwnRfqDetailDto> Handle(GetOwnRfqQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DetailAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<OwnRfqAttachmentDto>> Handle(ListOwnRfqAttachmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return AttachmentsAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RfqFile> Handle(DownloadOwnRfqAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DownloadAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OwnRfqQuoteDto> Handle(SubmitOwnRfqBidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return BidAsync(request.Token, request.RfqId, request.Bid, once: false, request.Client, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OwnRfqQuoteDto> Handle(SubmitOwnRfqQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = request.Input;
        var bid = new SubmitRfqBidCommand(Token: null)
        {
            Action = SubmitRfqBidCommand.SubmitAction,
            QuoteReference = input.QuoteReference,
            ValidUntil = input.ValidUntil,
            GeneralNotes = input.Notes,
            Lines = [.. input.Lines!.Select(l => new RfqBidLineInput { RfqLineId = l.RfqLineId, UnitPrice = l.UnitPrice, QuotedQuantity = l.Quantity, TaxRate = l.TaxRate, LeadTimeDays = l.LeadTimeDays ?? input.LeadTimeDays })],
            IpAddress = request.Client?.IpAddress,
            UserAgent = request.Client?.UserAgent,
        };
        return BidAsync(request.Token, request.RfqId, bid, once: true, request.Client, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeclineOwnRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DeclineAsync(request, cancellationToken);
    }

    private async Task<OwnRfqDetailDto> DetailAsync(GetOwnRfqQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.RfqId, cancellationToken).ConfigureAwait(false);
        return await desk.DetailAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<OwnRfqAttachmentDto>> AttachmentsAsync(ListOwnRfqAttachmentsQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.RfqId, cancellationToken).ConfigureAwait(false);
        var rfqId = session.Portal.Rfq.Id;
        var attachments = await records.Attachments.ListAsync(a => a.RfqId == rfqId && a.IsVisibleToSuppliers, cancellationToken).ConfigureAwait(false);
        return [.. attachments.OrderBy(a => a.CreatedAt).Select(a => new OwnRfqAttachmentDto(a.Id, a.FileName, a.MimeType, a.FileSizeBytes))];
    }

    private async Task<RfqFile> DownloadAsync(DownloadOwnRfqAttachmentQuery request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.RfqId, cancellationToken).ConfigureAwait(false);
        var attachment = await records.Attachments.GetByIdAsync(request.AttachmentId, cancellationToken).ConfigureAwait(false);
        if (attachment is null || attachment.RfqId != session.Portal.Rfq.Id || !attachment.IsVisibleToSuppliers)
        {
            throw SupplierPortalErrors.Missing("document");
        }

        var file = await files.LoadAsync(attachment.StoragePath, attachment.FileName, attachment.MimeType, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(session.Identity, "rfq_attachment_downloaded", "rfq_attachment", attachment.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }

    private async Task<bool> DeclineAsync(DeclineOwnRfqCommand request, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(request.Token, request.RfqId, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(session.Identity, "rfq_declined", "rfq", session.Portal.Rfq.Id, request.Client, cancellationToken).ConfigureAwait(false);
        await decliner.DeclineAsync(session.Portal, request.Reason, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<OwnRfqQuoteDto> BidAsync(string? token, Guid rfqId, SubmitRfqBidCommand bid, bool once, SupplierPortalClient? client, CancellationToken cancellationToken)
    {
        var session = await desk.OpenAsync(token, rfqId, cancellationToken).ConfigureAwait(false);
        var supplierId = session.Identity.Supplier.Id;
        await desk.RequireMayQuoteAsync(supplierId, cancellationToken).ConfigureAwait(false);
        if (once && await desk.QuoteAsync(rfqId, supplierId, cancellationToken).ConfigureAwait(false) is { } sent && InvitationStatuses.IsEvaluatableBid(sent.Status))
        {
            throw SupplierPortalErrors.Invalid("quote_already_submitted", "lines", "A quote was already submitted for this request.");
        }

        await activity.SupplierAsync(session.Identity, bid.IsFinal ? "quote_submitted" : "quote_draft_saved", "rfq", rfqId, client, cancellationToken).ConfigureAwait(false);
        _ = await submitter.SubmitAsync(session.Portal, bid, cancellationToken).ConfigureAwait(false);
        return (await desk.QuoteAsync(rfqId, supplierId, cancellationToken).ConfigureAwait(false))!;
    }
}
