// <copyright file="SendSignatureEnvelopeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="SendSignatureEnvelopeCommand"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="sender">The sender of envelopes.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendSignatureEnvelopeCommandHandler(SignatureEnvelopeFinder finder, SignatureEnvelopeSender sender, SignaturePresenter presenter, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<SendSignatureEnvelopeCommand, SignatureEnvelopeDto>
{
    /// <inheritdoc/>
    public Task<SignatureEnvelopeDto> Handle(SendSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureEnvelopeDto> HandleCoreAsync(SendSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await sender.SendAsync(envelope, SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent), cancellationToken).ConfigureAwait(false);
        // The presenter reads the stored rows
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(envelope, cancellationToken).ConfigureAwait(false);
    }
}
