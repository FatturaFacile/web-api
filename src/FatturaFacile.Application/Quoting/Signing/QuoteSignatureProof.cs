// <copyright file="QuoteSignatureProof.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// The proof of a signature: the one-time code the customer typed, or the raw callback of the trust service provider with its
/// signature.
/// </summary>
/// <param name="Otp">The one-time code.</param>
/// <param name="Payload">The raw body of the callback of the provider.</param>
/// <param name="Signature">The HMAC-SHA256 of the raw body, in hexadecimal.</param>
public sealed record QuoteSignatureProof(string? Otp = null, string? Payload = null, string? Signature = null);
