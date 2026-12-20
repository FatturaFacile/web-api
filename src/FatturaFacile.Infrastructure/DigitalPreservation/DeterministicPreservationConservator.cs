// <copyright file="DeterministicPreservationConservator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.Infrastructure.DigitalPreservation;

/// <summary>
/// The conservator used until a provider is configured: it takes every batch and answers a receipt that depends only on the batch,
/// so the same batch always gets the same reference. It reaches no external service.
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class DeterministicPreservationConservator(IDateTimeProvider clock) : IPreservationConservator
{
    /// <summary>The prefix of the references.</summary>
    public const string ReferencePrefix = "LOCAL-";

    /// <inheritdoc/>
    public Task<ConservatorReceipt> DeliverAsync(ConservatorSubmission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        var digest = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{submission.BatchNumber}|{submission.PdaSha256}")));
        var reference = ReferencePrefix + digest[..16].ToUpperInvariant();
        var receipt = string.Create(CultureInfo.InvariantCulture, $"RDV|{reference}|{submission.PdaSha256}|{submission.ItemCount}");
        return Task.FromResult(new ConservatorReceipt(reference, receipt, clock.UtcNow));
    }

    /// <inheritdoc/>
    public Task<bool> TestConnectionAsync(string provider, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(provider);
        return Task.FromResult(string.Equals(provider, PreservationProviders.Local, StringComparison.Ordinal));
    }
}
