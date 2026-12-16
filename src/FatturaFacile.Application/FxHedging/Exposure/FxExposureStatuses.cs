// <copyright file="FxExposureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The status of an exposure bucket against the hedge ratio policy.</summary>
public static class FxExposureStatuses
{
    /// <summary>There is no exposure and no hedge.</summary>
    public const string NoExposure = "no_exposure";

    /// <summary>The hedge ratio is below the minimum of the policy.</summary>
    public const string UnderHedged = "under_hedged";

    /// <summary>The hedge ratio is inside the policy.</summary>
    public const string WithinPolicy = "within_policy";

    /// <summary>The hedge ratio is above the maximum of the policy, or there is a hedge without exposure.</summary>
    public const string OverHedged = "over_hedged";

    /// <summary>The currency is the reporting currency: nothing to hedge.</summary>
    public const string Reporting = "reporting_currency";
}
