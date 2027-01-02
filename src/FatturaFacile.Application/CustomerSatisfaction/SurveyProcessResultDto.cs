// <copyright file="SurveyProcessResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The outcome of a sending run.
/// </summary>
/// <param name="Sent">The messages sent.</param>
/// <param name="Failed">The messages the provider refused.</param>
/// <param name="Suppressed">The invitations that could no longer be sent.</param>
public sealed record SurveyProcessResultDto(int Sent, int Failed, int Suppressed);
