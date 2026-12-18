// <copyright file="OnboardingTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>A template of onboarding tasks.</summary>
public sealed record OnboardingTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind: onboarding or offboarding.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the tasks.</summary>
    public IReadOnlyList<OnboardingTemplateTaskDto> Tasks { get; init; } = [];

    /// <summary>Gets the instant the template was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
