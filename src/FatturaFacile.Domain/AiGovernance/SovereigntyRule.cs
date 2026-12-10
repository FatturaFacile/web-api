// <copyright file="SovereigntyRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The sovereignty rules of a route (Laravel "SovereigntyRule"). Confidential and restricted (HR, health, legal) data may only go to
/// a model that runs on the infrastructure of the company, or to a Swiss or EU deployment with zero data retention. Every other
/// class still has to respect the regions the company allows and, when the company enforces it, zero data retention on cloud routes.
/// </summary>
public static class SovereigntyRule
{
    /// <summary>Determines whether a route may carry the data of a class.</summary>
    /// <param name="dataSensitivityClass">The class of the data.</param>
    /// <param name="sovereignLocal">Whether the route runs on the infrastructure of the company.</param>
    /// <param name="region">The region of the route.</param>
    /// <param name="zeroDataRetention">Whether the provider keeps nothing.</param>
    /// <param name="allowedRegions">The regions of the policy of the company: CH, EU and/or GLOBAL (GLOBAL also opens the US region).</param>
    /// <param name="zeroDataRetentionEnforced">Whether the policy demands zero data retention on cloud routes.</param>
    /// <returns>True when the route is allowed.</returns>
    public static bool Allows(
        string dataSensitivityClass,
        bool sovereignLocal,
        string region,
        bool zeroDataRetention,
        IReadOnlyCollection<string> allowedRegions,
        bool zeroDataRetentionEnforced = false)
    {
        ArgumentNullException.ThrowIfNull(allowedRegions);
        if (sovereignLocal)
        {
            return true;
        }

        var sovereignBreach = DataSensitivityClasses.RequiresSovereignRoute(dataSensitivityClass) && (!RegionCodes.IsSovereign(region) || !zeroDataRetention);
        var retentionBreach = zeroDataRetentionEnforced && !zeroDataRetention;
        return !sovereignBreach
            && !retentionBreach
            && (allowedRegions.Contains(RegionCodes.PolicyKey(region), StringComparer.Ordinal) || allowedRegions.Contains("GLOBAL", StringComparer.Ordinal));
    }
}
