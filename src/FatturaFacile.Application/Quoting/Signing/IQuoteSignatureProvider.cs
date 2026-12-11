// <copyright file="IQuoteSignatureProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// A way of collecting the electronic signature of a customer on a proposal (Laravel "ElectronicSignaturePort"): the one-time code
/// of a simple signature, or the ceremony of a trust service provider for the advanced and qualified ones.
/// </summary>
public interface IQuoteSignatureProvider
{
    /// <summary>
    /// Gets the name of the provider stored on the envelopes.
    /// </summary>
    public string Provider { get; }

    /// <summary>
    /// Starts the signature: sends the one-time code or prepares the ceremony. The caller saves the envelope.
    /// </summary>
    /// <param name="quote">The proposal.</param>
    /// <param name="envelope">The envelope of the signature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the customer must do next.</returns>
    public Task<QuoteSignatureStepDto> InitiateAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken);

    /// <summary>
    /// Checks the proof the customer or the provider gives that the signature happened.
    /// </summary>
    /// <param name="envelope">The envelope of the signature.</param>
    /// <param name="proof">The proof.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verification data kept with the envelope.</returns>
    public Task<IReadOnlyDictionary<string, object?>> VerifyAsync(CpqSignatureEnvelope envelope, QuoteSignatureProof proof, CancellationToken cancellationToken);
}
