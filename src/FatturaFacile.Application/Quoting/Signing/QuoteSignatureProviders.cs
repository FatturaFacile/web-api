// <copyright file="QuoteSignatureProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Picks the provider of a signature level (Laravel "SignatureAdapterResolver"): the simple signature uses the one-time code, the
/// advanced and qualified ones the trust service provider.
/// </summary>
/// <param name="otp">The one-time code provider.</param>
/// <param name="tsp">The trust service provider.</param>
public sealed class QuoteSignatureProviders(NativeOtpSignatureProvider otp, QualifiedTspSignatureProvider tsp)
{
    /// <summary>
    /// Gets the provider of a level.
    /// </summary>
    /// <param name="level">The signature level.</param>
    /// <returns>The provider.</returns>
    public IQuoteSignatureProvider For(string level) =>
        string.Equals(level, CpqSignatureLevels.SesOtp, StringComparison.Ordinal) ? otp : tsp;
}
