// <copyright file="SandboxCustomsAssessmentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// The source of the channels without a transport: the local and sandbox channels hold no decisions, live e-dec is not
/// available.
/// </summary>
public sealed class SandboxCustomsAssessmentSource : ICustomsAssessmentSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsAssessmentReference>> ListAsync(string channel, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        string.Equals(channel, CustomsChannels.Edec, StringComparison.Ordinal)
            ? Task.FromException<IReadOnlyList<CustomsAssessmentReference>>(CustomsErrors.ChannelUnavailable())
            : Task.FromResult<IReadOnlyList<CustomsAssessmentReference>>([]);

    /// <inheritdoc/>
    public Task<CustomsRetrievedAssessment> FetchAsync(string channel, CustomsAssessmentReference reference, CancellationToken cancellationToken) =>
        Task.FromException<CustomsRetrievedAssessment>(CustomsErrors.ChannelUnavailable());
}
