// <copyright file="LoggingEnforcementSubmissionChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dossiers;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.DebtCollection;

/// <summary>
/// Stands in until an electronic filing channel to the enforcement offices (eSchKG, a certified mailbox) is connected: it logs the
/// submission and accepts it without a protocol number, so the dossier is recorded as submitted exactly as the legacy "submit" action did
/// (the user hands the printed or e-mailed request to the office). It transmits nothing.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingEnforcementSubmissionChannel(ILogger<LoggingEnforcementSubmissionChannel> logger) : IEnforcementSubmissionChannel
{
    /// <inheritdoc/>
    public Task<EnforcementSubmissionResult> SubmitAsync(EnforcementSubmission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        Recorded(logger, submission.DossierId, submission.Number, submission.Office?.Name);
        return Task.FromResult(EnforcementSubmissionResult.Accept(reference: null));
    }

    [LoggerMessage(EventId = 2210, Level = LogLevel.Warning, Message = "Dossier {DossierId} ({Number}) was recorded as submitted to enforcement office {Office}: no electronic filing channel is configured, nothing was transmitted")]
    private static partial void Recorded(ILogger logger, Guid dossierId, string number, string? office);
}
