// <copyright file="ReviseEbillTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="ReviseEbillTransmissionCommand"/>.
/// </summary>
/// <param name="store">The transmissions.</param>
/// <param name="settings">The issuers.</param>
/// <param name="transmitter">The transmitter.</param>
public sealed class ReviseEbillTransmissionCommandHandler(EbillTransmissionStore store, EbillSettingStore settings, EbillTransmitter transmitter)
    : IRequestHandler<ReviseEbillTransmissionCommand, EbillTransmissionDto>
{
    /// <inheritdoc />
    public Task<EbillTransmissionDto> Handle(ReviseEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillTransmissionDto> HandleCoreAsync(ReviseEbillTransmissionCommand request, CancellationToken cancellationToken)
    {
        var previous = await store.RequireAsync(request.TransmissionId, cancellationToken).ConfigureAwait(false);
        var issuer = previous.IssuerSettingId is { } issuerId
            ? await settings.RequireAsync(issuerId, cancellationToken).ConfigureAwait(false)
            : null;
        var transmission = await transmitter.SendAsync(previous.InvoiceId, issuer, previous, cancellationToken).ConfigureAwait(false);
        return EbillTransmissionPresenter.Present(transmission);
    }
}
