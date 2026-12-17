// <copyright file="MesProfileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>The shape of the profile read by the MES.</summary>
public static class MesProfileRules
{
    private static readonly string[] TagRoles = ["Running", "Alarm", "Setup", "Speed", "TotalCounter", "GoodCounter", "Power", "EnergyCumulative"];

    /// <summary>Tells whether a profile has only known keys with acceptable values.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsValid(JsonElement profile) =>
        profile.ValueKind == JsonValueKind.Object
        && profile.GetRawText().Length <= 8000
        && Properties(profile, (name, value) => name switch
        {
            "tag_roles" => value.ValueKind == JsonValueKind.Object
                && value.GetPropertyCount() <= 100
                && Properties(value, (_, role) => Text(role, TagRoles)),
            "debounce_ms" => Whole(value, 0, 600_000),
            "stale_after_s" => Whole(value, 1, 86_400),
            "counter" => value.ValueKind == JsonValueKind.Object && Properties(value, (key, child) => key switch
            {
                "rollover_modulus" => child.ValueKind == JsonValueKind.Null || Whole(child, 2, long.MaxValue),
                "max_delta_per_sample" => Whole(child, 1, long.MaxValue),
                _ => false,
            }),
            "oee_policy" => value.ValueKind == JsonValueKind.Object && Properties(value, (key, child) => key switch
            {
                "version" => Whole(child, 1, int.MaxValue),
                "setup" => Text(child, ["AvailabilityLoss", "PlannedExcluded"]),
                "gap" => Text(child, ["ExcludeFromPlanned", "CountAsDowntime"]),
                _ => false,
            }),
            _ => false,
        });

    private static bool Properties(JsonElement element, Func<string, JsonElement, bool> accepts)
    {
        using var properties = element.EnumerateObject();
        foreach (var property in properties)
        {
            if (!accepts(property.Name, property.Value))
            {
                return false;
            }
        }

        return true;
    }

    private static bool Text(JsonElement value, string[] allowed) =>
        value.ValueKind == JsonValueKind.String && allowed.Contains(value.GetString(), StringComparer.Ordinal);

    private static bool Whole(JsonElement value, long min, long max) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var number) && number >= min && number <= max;
}
