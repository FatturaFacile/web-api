// <copyright file="VerifySignatureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="VerifySignatureQuery"/>.</summary>
/// <param name="verifier">The verifier.</param>
public sealed class VerifySignatureQueryHandler(SignatureVerifier verifier) : IRequestHandler<VerifySignatureQuery, SignatureVerificationDto>
{
    /// <inheritdoc/>
    public Task<SignatureVerificationDto> Handle(VerifySignatureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request switch
        {
            { File: { } file } => verifier.ByFileAsync(file, cancellationToken),
            { Sha256: { Length: > 0 } sha256 } => verifier.ByHashAsync(sha256, cancellationToken),
            _ => verifier.ByCodeAsync(request.Code ?? string.Empty, cancellationToken),
        };
    }
}
