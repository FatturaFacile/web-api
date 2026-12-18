// <copyright file="OnboardingTemplateTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>A task of an onboarding template.</summary>
/// <param name="Title">The title.</param>
/// <param name="DueAfterDays">The days after the start the task is due.</param>
public sealed record OnboardingTemplateTaskDto(string Title, int? DueAfterDays);
