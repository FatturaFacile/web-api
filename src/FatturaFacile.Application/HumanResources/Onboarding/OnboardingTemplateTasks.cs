// <copyright file="OnboardingTemplateTasks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Writes and reads the tasks of an onboarding template, which are stored as JSON.</summary>
public static class OnboardingTemplateTasks
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, PropertyNameCaseInsensitive = true };

    /// <summary>Writes the tasks.</summary>
    /// <param name="tasks">The tasks.</param>
    /// <returns>The JSON.</returns>
    public static string Write(IReadOnlyList<OnboardingTemplateTaskDto> tasks) => JsonSerializer.Serialize(tasks, Options);

    /// <summary>Reads the tasks.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The tasks.</returns>
    public static IReadOnlyList<OnboardingTemplateTaskDto> Read(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<OnboardingTemplateTaskDto>>(json, Options) ?? [];
}
