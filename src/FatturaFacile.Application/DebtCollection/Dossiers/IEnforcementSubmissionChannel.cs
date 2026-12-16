// <copyright file="IEnforcementSubmissionChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>
/// The external channel that hands a Betreibungsbegehren to the enforcement office (an electronic filing such as eSchKG, a certified mailbox
/// or an e-mail to the office). The implementation of the host decides; until one is connected the dossier is submitted by hand and
/// the logging channel of the infrastructure only records it.
/// </summary>
public interface IEnforcementSubmissionChannel
{
    /// <summary>Hands a request to the enforcement office.</summary>
    /// <param name="submission">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the channel answered.</returns>
    public Task<EnforcementSubmissionResult> SubmitAsync(EnforcementSubmission submission, CancellationToken cancellationToken);
}
