import os

os.chdir(r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Application\Buying\Rfqs")
HEAD = '// <copyright file="{n}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'


def w(name, body):
    open(name + ".cs", "w", encoding="utf-8").write(HEAD.format(n=name) + body)


w("RfqPortalContext", """using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// The invitation and request a portal token points to, or why it was refused.
/// </summary>
/// <param name="Status">The outcome of the lookup.</param>
/// <param name="Invitation">The invitation, when the token is valid.</param>
/// <param name="Rfq">The request, when the token is valid.</param>
public sealed record RfqPortalContext(PortalStatus Status, RfqInvitation? Invitation = null, Rfq? Rfq = null);
""")
w("RfqPortalAccess", """using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Resolves a supplier portal token (looked up by its hash across tenants), switches the request to the tenant of the
/// invitation and refuses unknown tokens (401), expired links and closed requests (410).
/// </summary>
/// <param name="invitations">The invitation repository.</param>
/// <param name="rfqs">The request repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
public sealed class RfqPortalAccess(IRepository<RfqInvitation> invitations, IRepository<Rfq> rfqs, ITenantProvider tenants, IDateTimeProvider clock)
{
    /// <summary>
    /// Resolves a token for reading.
    /// </summary>
    /// <param name="token">The raw token from the portal link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context, or the refusal.</returns>
    public Task<RfqPortalContext> ResolveAsync(string? token, CancellationToken cancellationToken) => ResolveCoreAsync(token, forBidding: false, cancellationToken);

    /// <summary>
    /// Resolves a token for bidding or declining: the request must be open and before its deadline.
    /// </summary>
    /// <param name="token">The raw token from the portal link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context, or the refusal.</returns>
    public Task<RfqPortalContext> ResolveForBiddingAsync(string? token, CancellationToken cancellationToken) => ResolveCoreAsync(token, forBidding: true, cancellationToken);

    private async Task<RfqPortalContext> ResolveCoreAsync(string? token, bool forBidding, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return new RfqPortalContext(PortalStatus.InvalidToken);
        }

        var hash = RfqTokens.Hash(token);
        RfqInvitation? invitation;
        using (tenants.BeginGlobalScope())
        {
            invitation = (await invitations.ListAsync(i => i.AccessTokenHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }

        if (invitation is null)
        {
            return new RfqPortalContext(PortalStatus.InvalidToken);
        }

        tenants.SetTenant(invitation.TenantId);
        var now = clock.UtcNow;
        var rfq = await rfqs.GetByIdAsync(invitation.RfqId, cancellationToken).ConfigureAwait(false);
        var gone = rfq is null
            || (invitation.TokenExpiresAt is { } expires && expires < now)
            || StatusMatch.In(rfq.Status, RfqStatuses.Draft, RfqStatuses.Cancelled)
            || (forBidding && (!RfqStatuses.IsOpenForBidding(rfq.Status) || rfq.EffectiveDeadline() <= now));
        return gone ? new RfqPortalContext(PortalStatus.Gone) : new RfqPortalContext(PortalStatus.Ok, invitation, rfq);
    }
}
""")
w("ViewRfqPortalCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Opens the supplier portal of an invitation: returns the request as the supplier sees it and records the first view.
/// </summary>
/// <param name="Token">The raw portal token.</param>
public sealed record ViewRfqPortalCommand(string? Token) : ICommand<PortalResult<RfqPortalDto>>, ITransactionalRequest;
""")
w("ViewRfqPortalCommandHandler", """using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="ViewRfqPortalCommand"/>. Only the attachments marked visible to suppliers are listed, and the bid shown
/// is the one of the invited supplier.
/// </summary>
/// <param name="access">The portal token resolver.</param>
/// <param name="lines">The request line repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ViewRfqPortalCommandHandler(
    RfqPortalAccess access,
    IRepository<RfqLine> lines,
    IRepository<RfqAttachment> attachments,
    IRepository<RfqInvitation> invitations,
    RfqAssembler assembler,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ViewRfqPortalCommand, PortalResult<RfqPortalDto>>
{
    /// <inheritdoc/>
    public Task<PortalResult<RfqPortalDto>> Handle(ViewRfqPortalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalResult<RfqPortalDto>> HandleCoreAsync(ViewRfqPortalCommand command, CancellationToken cancellationToken)
    {
        var context = await access.ResolveAsync(command.Token, cancellationToken).ConfigureAwait(false);
        if (context.Status != PortalStatus.Ok)
        {
            return PortalResult<RfqPortalDto>.Refused(context.Status);
        }

        var rfq = context.Rfq!;
        var invitation = context.Invitation!;
        if (invitation.FirstViewedAt is null)
        {
            invitation.MarkViewed(clock.UtcNow);
            invitations.Update(invitation);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var rows = (await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).Select(RfqAssembler.Map).ToList();
        var files = (await attachments.ListAsync(a => a.RfqId == rfq.Id && a.IsVisibleToSuppliers, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.CreatedAt).Select(RfqAssembler.Map).ToList();
        var bid = (await assembler.BidsAsync(rfq.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault(b => b.InvitationId == invitation.Id);
        var view = new RfqPortalDto(rfq.Id, rfq.RfqNumber, rfq.Title, rfq.Description, rfq.Status, rfq.Currency, rfq.Incoterms, rfq.EffectiveDeadline(), rfq.ExpectedDeliveryDate, invitation.Status, rows, files, bid);
        return PortalResult<RfqPortalDto>.Success(view);
    }
}
""")
w("DownloadRfqPortalAttachmentQuery", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Downloads an attachment visible to suppliers through the portal.
/// </summary>
/// <param name="Token">The raw portal token.</param>
/// <param name="AttachmentId">The attachment identifier.</param>
public sealed record DownloadRfqPortalAttachmentQuery(string? Token, Guid AttachmentId) : IQuery<PortalResult<RfqAttachmentFile>>;
""")
w("DownloadRfqPortalAttachmentQueryHandler", """using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="DownloadRfqPortalAttachmentQuery"/>: hidden attachments answer as not found.
/// </summary>
/// <param name="access">The portal token resolver.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="store">The file store.</param>
public sealed class DownloadRfqPortalAttachmentQueryHandler(RfqPortalAccess access, IRepository<RfqAttachment> attachments, IRfqAttachmentStore store)
    : IRequestHandler<DownloadRfqPortalAttachmentQuery, PortalResult<RfqAttachmentFile>>
{
    /// <inheritdoc/>
    public Task<PortalResult<RfqAttachmentFile>> Handle(DownloadRfqPortalAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalResult<RfqAttachmentFile>> HandleCoreAsync(DownloadRfqPortalAttachmentQuery query, CancellationToken cancellationToken)
    {
        var context = await access.ResolveAsync(query.Token, cancellationToken).ConfigureAwait(false);
        if (context.Status != PortalStatus.Ok)
        {
            return PortalResult<RfqAttachmentFile>.Refused(context.Status);
        }

        var rfqId = context.Rfq!.Id;
        var attachment = (await attachments.ListAsync(a => a.Id == query.AttachmentId && a.RfqId == rfqId && a.IsVisibleToSuppliers, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), query.AttachmentId);
        var content = await store.ReadAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RfqAttachment), query.AttachmentId);
        return PortalResult<RfqAttachmentFile>.Success(new RfqAttachmentFile(content, attachment.FileName, attachment.MimeType));
    }
}
""")
w("SubmitRfqPortalBidCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Submits (or revises) the bid of the supplier behind a portal token.
/// </summary>
/// <param name="Token">The raw portal token.</param>
/// <param name="Bid">The bid.</param>
/// <param name="IpAddress">The caller address.</param>
/// <param name="UserAgent">The caller user agent.</param>
public sealed record SubmitRfqPortalBidCommand(string? Token, RfqBidInput Bid, string? IpAddress = null, string? UserAgent = null)
    : ICommand<PortalResult<RfqBidDto>>, ITransactionalRequest;
""")
w("SubmitRfqPortalBidCommandValidator", """using FluentValidation;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Validates <see cref="SubmitRfqPortalBidCommand"/>: a well-formed bid is required.
/// </summary>
public sealed class SubmitRfqPortalBidCommandValidator : AbstractValidator<SubmitRfqPortalBidCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitRfqPortalBidCommandValidator"/> class.
    /// </summary>
    public SubmitRfqPortalBidCommandValidator() => _ = RuleFor(c => c.Bid).SetValidator(new RfqBidInputValidator());
}
""")
w("SubmitRfqPortalBidCommandHandler", """using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="SubmitRfqPortalBidCommand"/>: a declined or already decided invitation answers 410.
/// </summary>
/// <param name="access">The portal token resolver.</param>
/// <param name="writer">The bid writer.</param>
/// <param name="events">The document event recorder.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitRfqPortalBidCommandHandler(
    RfqPortalAccess access,
    RfqBidWriter writer,
    IDocumentEventRecorder events,
    RfqAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitRfqPortalBidCommand, PortalResult<RfqBidDto>>
{
    /// <inheritdoc/>
    public Task<PortalResult<RfqBidDto>> Handle(SubmitRfqPortalBidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalResult<RfqBidDto>> HandleCoreAsync(SubmitRfqPortalBidCommand command, CancellationToken cancellationToken)
    {
        var context = await access.ResolveForBiddingAsync(command.Token, cancellationToken).ConfigureAwait(false);
        if (context.Status != PortalStatus.Ok)
        {
            return PortalResult<RfqBidDto>.Refused(context.Status);
        }

        var rfq = context.Rfq!;
        var invitation = context.Invitation!;
        if (!InvitationStatuses.CanSubmitBid(invitation.Status))
        {
            return PortalResult<RfqBidDto>.Refused(PortalStatus.Gone);
        }

        var bid = await writer.SubmitAsync(rfq, invitation, command.Bid, (command.IpAddress, command.UserAgent), cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.Rfq, rfq.Id, "quote_received", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var dto = (await assembler.BidsAsync(rfq.Id, cancellationToken).ConfigureAwait(false)).First(b => b.Id == bid.Id);
        return PortalResult<RfqBidDto>.Success(dto);
    }
}
""")
w("DeclineRfqPortalCommand", """using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Declines the invitation behind a portal token.
/// </summary>
/// <param name="Token">The raw portal token.</param>
/// <param name="Reason">The optional reason.</param>
public sealed record DeclineRfqPortalCommand(string? Token, string? Reason = null) : ICommand<PortalResult<bool>>, ITransactionalRequest;
""")
w("DeclineRfqPortalCommandValidator", """using FluentValidation;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Validates <see cref="DeclineRfqPortalCommand"/>: the reason is at most 1000 characters.
/// </summary>
public sealed class DeclineRfqPortalCommandValidator : AbstractValidator<DeclineRfqPortalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeclineRfqPortalCommandValidator"/> class.
    /// </summary>
    public DeclineRfqPortalCommandValidator() =>
        _ = RuleFor(c => c.Reason)
            .MaximumLength(1000)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
}
""")
w("DeclineRfqPortalCommandHandler", """using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Buying.Rfqs;

/// <summary>
/// Handles <see cref="DeclineRfqPortalCommand"/>: only an invitation that has not answered yet can decline (410 otherwise).
/// </summary>
/// <param name="access">The portal token resolver.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="events">The document event recorder.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeclineRfqPortalCommandHandler(
    RfqPortalAccess access,
    IRepository<RfqInvitation> invitations,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeclineRfqPortalCommand, PortalResult<bool>>
{
    /// <inheritdoc/>
    public Task<PortalResult<bool>> Handle(DeclineRfqPortalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalResult<bool>> HandleCoreAsync(DeclineRfqPortalCommand command, CancellationToken cancellationToken)
    {
        var context = await access.ResolveForBiddingAsync(command.Token, cancellationToken).ConfigureAwait(false);
        if (context.Status != PortalStatus.Ok)
        {
            return PortalResult<bool>.Refused(context.Status);
        }

        var invitation = context.Invitation!;
        if (!InvitationStatuses.CanDecline(invitation.Status))
        {
            return PortalResult<bool>.Refused(PortalStatus.Gone);
        }

        invitation.Decline(command.Reason?.Trim(), clock.UtcNow);
        invitations.Update(invitation);
        await events.RecordAsync(DocumentTypes.Rfq, context.Rfq!.Id, "invitation_declined", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PortalResult<bool>.Success(value: true);
    }
}
""")
print("ok")
