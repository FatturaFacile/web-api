// <copyright file="GetSignatureEnvelopeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetSignatureEnvelopeQuery"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetSignatureEnvelopeQueryHandler(SignatureEnvelopeFinder finder, SignaturePresenter presenter)
    : IRequestHandler<GetSignatureEnvelopeQuery, SignatureEnvelopeDto>
{
    /// <inheritdoc/>
    public Task<SignatureEnvelopeDto> Handle(GetSignatureEnvelopeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureEnvelopeDto> HandleCoreAsync(GetSignatureEnvelopeQuery request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(envelope, cancellationToken).ConfigureAwait(false);
    }
}
