// <copyright file="RemindSignatureEnvelopeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="RemindSignatureEnvelopeCommand"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="currentUser">The current user.</param>
public sealed class RemindSignatureEnvelopeCommandHandler(SignatureEnvelopeFinder finder, SigningEngine engine, ICurrentUserService currentUser)
    : IRequestHandler<RemindSignatureEnvelopeCommand, SignatureReminderDto>
{
    /// <inheritdoc/>
    public Task<SignatureReminderDto> Handle(RemindSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureReminderDto> HandleCoreAsync(RemindSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!SignatureEnvelopeStatuses.IsOpen(envelope.Status))
        {
            throw SignatureErrors.EnvelopeClosed();
        }

        var count = await engine.RemindPendingAsync(envelope, SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent), cancellationToken).ConfigureAwait(false);
        return count == 0 ? throw SignatureErrors.NothingToRemind() : new SignatureReminderDto(count);
    }
}
