// <copyright file="TeleworkRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Remote work threshold of a permit profile.</summary>
public static class TeleworkRules
{
    private const decimal WarningPercent = 20m;

    /// <summary>Computes the share of the yearly working days worked remotely.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The percentage.</returns>
    public static decimal Percentage(WorkPermitProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return Math.Round(profile.RemoteWorkDaysUsedYtd * 100m / Math.Max(1, profile.AnnualWorkingDaysBaseline), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Grades the share against the cap.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>"ok", "warning" or "critical".</returns>
    public static string AlertLevel(WorkPermitProfile profile)
    {
        var percentage = Percentage(profile);
        var below = percentage >= WarningPercent ? "warning" : "ok";
        return percentage >= profile.RemoteWorkDaysCapPercent ? "critical" : below;
    }
}
