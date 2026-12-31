// <copyright file="DuplicateMatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A stored partner that a record would duplicate.</summary>
/// <param name="Partner">The partner.</param>
/// <param name="SimilarityScorePercentage">The similarity, 0 to 100.</param>
/// <param name="MatchReasons">Why it matches.</param>
/// <param name="NameSimilarity">The name similarity, 0 to 1.</param>
/// <param name="CandidateId">The stored candidate, if persisted.</param>
public sealed record DuplicateMatchDto(
    PartnerSummaryDto Partner,
    int SimilarityScorePercentage,
    IReadOnlyList<string> MatchReasons,
    double NameSimilarity,
    Guid? CandidateId);
