// <copyright file="ISignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Verifies the S/MIME signature of a message.
/// </summary>
public interface ISignatureVerifier
{
    /// <summary>Verifies integrity, signer validity and trust.</summary>
    /// <param name="rawMessage">The raw message.</param>
    /// <param name="at">The date the message was certified.</param>
    /// <returns>The verdict.</returns>
    public SignatureVerification Verify(ReadOnlyMemory<byte> rawMessage, DateTime at);
}
