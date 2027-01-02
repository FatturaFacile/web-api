// <copyright file="PublicSurveyPromptsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The follow-up questions of the public page.
/// </summary>
/// <param name="Low">For the bad answers.</param>
/// <param name="Mid">For the middle answers.</param>
/// <param name="High">For the good answers.</param>
public sealed record PublicSurveyPromptsDto(string? Low, string? Mid, string? High);
