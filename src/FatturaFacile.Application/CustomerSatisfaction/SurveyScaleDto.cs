// <copyright file="SurveyScaleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The range of the scores of an instrument.
/// </summary>
/// <param name="Min">The lowest score.</param>
/// <param name="Max">The highest score.</param>
public sealed record SurveyScaleDto(int Min, int Max);
