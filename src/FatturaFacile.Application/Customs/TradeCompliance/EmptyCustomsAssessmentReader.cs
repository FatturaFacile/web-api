// <copyright file="EmptyCustomsAssessmentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>
/// The reader until the assessment decisions are ported (T1-235): none is archived, so every accepted export still lacks
/// its proof.
/// </summary>
public sealed class EmptyCustomsAssessmentReader : ICustomsAssessmentReader
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsAssessmentSummaryDto>> ListAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CustomsAssessmentSummaryDto>>([]);
}
