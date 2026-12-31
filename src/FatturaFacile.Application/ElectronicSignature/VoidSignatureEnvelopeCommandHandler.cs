// <copyright file="VoidSignatureEnvelopeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="VoidSignatureEnvelopeCommand"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="store">The envelopes and recipients.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mailer">The mail sender.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VoidSignatureEnvelopeCommandHandler(
    SignatureEnvelopeFinder finder,
    SigningStore store,
    SignatureAuditTrail audit,
    SignatureMailer mailer,
    SignaturePresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VoidSignatureEnvelopeCommand, SignatureEnvelopeDto>
{
    /// <inheritdoc/>
    public Task<SignatureEnvelopeDto> Handle(VoidSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureEnvelopeDto> HandleCoreAsync(VoidSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (SignatureEnvelopeStatuses.IsFinal(envelope.Status))
        {
            throw SignatureErrors.EnvelopeClosed();
        }

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        var toTell = (await store.ActingAsync(envelope.Id, cancellationToken).ConfigureAwait(false))
            .Where(r => r.NotifiedAt is not null && SignatureRecipientStatuses.CanAct(r.Status))
            .ToList();
        envelope.Status = SignatureEnvelopeStatuses.Cancelled;
        store.Update(envelope);
        await store.CancelOpenAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.EnvelopeCancelled,
            SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent),
            recipientId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        foreach (var recipient in toTell)
        {
            await mailer.SendAsync(
                new SignatureMail("voided", recipient.Email, recipient.FullName, envelope.CreatedBy, envelope.Locale, envelope.Title, envelope.Subject, envelope.Message, Token: null, envelope.VerificationCode, envelope.ExpiresAt, reason),
                cancellationToken).ConfigureAwait(false);
        }

        // The presenter reads the stored rows
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(envelope, cancellationToken).ConfigureAwait(false);
    }
}
