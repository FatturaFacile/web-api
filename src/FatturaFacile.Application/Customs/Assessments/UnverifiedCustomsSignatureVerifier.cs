// <copyright file="UnverifiedCustomsSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// The verifier while the WS-Security check against the BAZG trust anchors is not available: it never claims that a
/// signature is verified.
/// </summary>
public sealed class UnverifiedCustomsSignatureVerifier : ICustomsSignatureVerifier
{
    /// <inheritdoc/>
    public CustomsSignatureCheck Verify(ReadOnlyMemory<byte>? envelope) => envelope is null
        ? new CustomsSignatureCheck(CustomsSignatureStatuses.NotSigned, "no_signed_message")
        : new CustomsSignatureCheck(CustomsSignatureStatuses.Unsupported, "verification_not_available");
}
