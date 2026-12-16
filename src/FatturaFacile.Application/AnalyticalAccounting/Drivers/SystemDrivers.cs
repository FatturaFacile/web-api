// <copyright file="SystemDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The system drivers every company starts with (Laravel "DriverValueService::ensureSystemDrivers"; fixed percentages carry their weights on the step).</summary>
public static class SystemDrivers
{
    private static readonly DriverTemplate[] Defaults =
    [
        new("AREA_SQM", "Occupied area", "m2"),
        new("HEADCOUNT_FTE", "Headcount (FTE)", "FTE"),
        new("MACHINE_HOURS", "Machine hours", "h"),
        new("REVENUE_VOLUME", "Revenue volume", "CHF"),
        new("FIXED_PERCENTAGE", "Fixed percentages", "%"),
    ];

    /// <summary>Gets the codes of the system drivers.</summary>
    public static IReadOnlyList<string> Codes { get; } = [.. Defaults.Select(d => d.Code)];

    /// <summary>Builds the system drivers whose code is not among the existing ones.</summary>
    /// <param name="existingCodes">The codes the tenant already has.</param>
    /// <returns>The drivers to create, in the order of the defaults.</returns>
    public static IReadOnlyList<AllocationDriver> Missing(IReadOnlySet<string> existingCodes)
    {
        ArgumentNullException.ThrowIfNull(existingCodes);
        var missing = new List<AllocationDriver>();
        foreach (var template in Defaults)
        {
            if (!existingCodes.Contains(template.Code))
            {
                missing.Add(new AllocationDriver { Code = template.Code, Name = template.Name, DriverType = template.Code, Unit = template.Unit, IsSystem = true, IsActive = true });
            }
        }

        return missing;
    }

    private sealed record DriverTemplate(string Code, string Name, string Unit);
}
