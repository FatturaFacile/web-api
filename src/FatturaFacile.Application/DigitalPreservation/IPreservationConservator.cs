// <copyright file="IPreservationConservator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The external conservator a sealed batch is handed to.</summary>
public interface IPreservationConservator
{
    /// <summary>Hands a sealed batch to the conservator.</summary>
    /// <param name="submission">What is handed over.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt of the conservator.</returns>
    /// <exception cref="PreservationConservatorException">The conservator could not be reached or refused the batch.</exception>
    public Task<ConservatorReceipt> DeliverAsync(ConservatorSubmission submission, CancellationToken cancellationToken);

    /// <summary>Checks that the conservator can be reached and accepts the credentials of the company.</summary>
    /// <param name="provider">The conservator, one of the preservation providers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the conservator answers; <see langword="false"/> when it cannot be reached, refuses the credentials or is not supported.</returns>
    public Task<bool> TestConnectionAsync(string provider, CancellationToken cancellationToken);
}
