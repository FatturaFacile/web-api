// <copyright file="OnboardingTemplateTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>A task of an onboarding or offboarding template.</summary>
/// <param name="Title">The title.</param>
/// <param name="DueAfterDays">The days after the start the task is due.</param>
/// <param name="Code">The code of an offboarding task (see <see cref="FatturaFacile.Domain.HumanResources.OffboardingTaskCodes"/>); left out for an onboarding task.</param>
public sealed record OnboardingTemplateTaskDto(string Title, int? DueAfterDays, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Code = null);
