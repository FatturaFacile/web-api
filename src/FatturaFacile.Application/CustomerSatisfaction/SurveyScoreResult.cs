// <copyright file="SurveyScoreResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The outcome of a score.
/// </summary>
/// <param name="Response">The answer.</param>
/// <param name="Created">Whether this call recorded it.</param>
public sealed record SurveyScoreResult(SurveyResponseDto Response, bool Created);
