// <copyright file="SurveyDefaultsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The outcome of the installation of the stock rules.
/// </summary>
/// <param name="Created">The rules created.</param>
public sealed record SurveyDefaultsResultDto(int Created);
