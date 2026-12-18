// <copyright file="RpResourceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The rules that turn contracts and employees into planning resources.</summary>
public static class RpResourceRules
{
    private const decimal FullTimeWeek = 40m;

    private const string DefaultSwissCanton = "TI";

    /// <summary>A full time week stated on a part time contract is scaled by the FTE; an explicit part time week is kept.</summary>
    /// <param name="weeklyHours">The weekly hours of the contract.</param>
    /// <param name="ftePercentage">The FTE percentage of the contract.</param>
    /// <returns>The weekly hours.</returns>
    public static decimal ContractWeek(decimal weeklyHours, decimal ftePercentage)
    {
        var fte = Math.Max(0m, ftePercentage) / 100m;
        return weeklyHours >= FullTimeWeek && fte is > 0m and < 1m ? weeklyHours * fte : weeklyHours;
    }

    /// <summary>The FTE ratio; a contract without one counts as full time.</summary>
    /// <param name="ftePercentage">The FTE percentage of the contract.</param>
    /// <returns>The ratio.</returns>
    public static decimal FteRatio(decimal ftePercentage) => ftePercentage > 0m ? ftePercentage / 100m : 1m;

    /// <summary>The first positive figure of the loaded cost, the contract rate and the employee rate.</summary>
    /// <param name="loadedCost">The loaded hourly cost of the contract.</param>
    /// <param name="hourlyRate">The hourly rate of the contract.</param>
    /// <param name="employeeRate">The hourly cost rate of the employee.</param>
    /// <returns>The hourly cost.</returns>
    public static decimal HourlyCost(decimal loadedCost, decimal hourlyRate, decimal employeeRate)
    {
        var contractRate = hourlyRate > 0m ? hourlyRate : employeeRate;
        return loadedCost > 0m ? loadedCost : contractRate;
    }

    /// <summary>The weekdays of terms.work_weekdays of the contract, else Monday to Friday.</summary>
    /// <param name="terms">The terms of the contract, a JSON object.</param>
    /// <returns>The ISO weekdays.</returns>
    public static IReadOnlyList<int> Weekdays(string? terms)
    {
        using var document = Parse(terms);
        var days = new List<int>();
        if (document is not null
            && document.RootElement.TryGetProperty("work_weekdays", out var configured)
            && configured.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < configured.GetArrayLength(); index++)
            {
                if (IsoDay(configured[index]) is { } day && !days.Contains(day))
                {
                    days.Add(day);
                }
            }
        }

        return days.Count > 0 ? days : [1, 2, 3, 4, 5];
    }

    /// <summary>The location of metadata.work_location of the employee, else the country of the tenant (Ticino in Switzerland).</summary>
    /// <param name="metadata">The metadata of the employee, a JSON object.</param>
    /// <param name="tenantCountry">The country of the tenant.</param>
    /// <returns>The location.</returns>
    public static RpWorkLocation Location(string? metadata, string tenantCountry)
    {
        ArgumentNullException.ThrowIfNull(tenantCountry);
        using var document = Parse(metadata);
        if (document is not null
            && document.RootElement.TryGetProperty("work_location", out var location)
            && location.ValueKind == JsonValueKind.Object
            && Text(location, "country") is { } country)
        {
            return new RpWorkLocation(country.ToUpperInvariant(), Text(location, "region")?.ToUpperInvariant(), Text(location, "municipality"));
        }

        var fallback = tenantCountry.ToUpperInvariant();
        return new RpWorkLocation(fallback, string.Equals(fallback, "CH", StringComparison.Ordinal) ? DefaultSwissCanton : null, Municipality: null);
    }

    private static int? IsoDay(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var day) && day is >= 1 and <= 7 ? day : null;

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text ? text : null;

    private static JsonDocument? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                return document;
            }

            document.Dispose();
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
