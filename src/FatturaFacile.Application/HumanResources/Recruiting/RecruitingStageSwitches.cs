// <copyright file="RecruitingStageSwitches.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads the stage switches a company keeps in its recruiting settings: a JSON object of stage to { "enabled": true|false }.</summary>
public static class RecruitingStageSwitches
{
    /// <summary>Tells whether a stage is switched on; only the configurable stages can be off, and a stage without a switch is on.</summary>
    /// <param name="pipeline">The JSON of the switches, or <see langword="null"/> when the company has no settings.</param>
    /// <param name="stage">The stage.</param>
    /// <returns><see langword="true"/> when the stage is on.</returns>
    public static bool IsEnabled(string? pipeline, string stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        if (!ApplicationStages.Configurable.Contains(stage, StringComparer.Ordinal) || string.IsNullOrWhiteSpace(pipeline))
        {
            return true;
        }

        try
        {
            using var document = JsonDocument.Parse(pipeline);
            return !IsOff(document.RootElement, stage);
        }
        catch (JsonException)
        {
            return true;
        }
    }

    private static bool IsOff(JsonElement root, string stage)
    {
        var isOff = false;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty(stage, out var config) && config.ValueKind == JsonValueKind.Object)
        {
            isOff = config.TryGetProperty("enabled", out var enabled) && enabled.ValueKind == JsonValueKind.False;
        }

        return isOff;
    }
}
