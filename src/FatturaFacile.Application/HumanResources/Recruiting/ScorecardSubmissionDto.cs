// <copyright file="ScorecardSubmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The result of submitting a scorecard.</summary>
/// <param name="Scorecard">The scorecard.</param>
/// <param name="Created">True when the scorecard is new, false when it replaced one of the same interviewer and stage.</param>
public sealed record ScorecardSubmissionDto(InterviewScorecardDto Scorecard, bool Created);
