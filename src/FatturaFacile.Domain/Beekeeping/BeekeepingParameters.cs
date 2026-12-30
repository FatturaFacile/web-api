// <copyright file="BeekeepingParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// Statutory and agronomic parameters of the beekeeping module (Laravel "config/beekeeping.php").
/// Review them every January.
/// </summary>
public static class BeekeepingParameters
{
    /// <summary>The radius a worker bee forages around the hive, in metres.</summary>
    public const int ForagingRadiusM = 3000;

    /// <summary>The honey moisture percentage that raises a warning.</summary>
    public const decimal MoistureWarning = 18.0m;

    /// <summary>The statutory honey moisture limit in percent.</summary>
    public const decimal MoistureLimit = 20.0m;

    /// <summary>The HMF value in mg/kg that raises a warning.</summary>
    public const decimal HmfWarning = 30.0m;

    /// <summary>The statutory HMF limit in mg/kg.</summary>
    public const decimal HmfLimit = 40.0m;

    /// <summary>The shelf life used for the best-before date of a jar lot, in months.</summary>
    public const int BestBeforeMonths = 24;

    /// <summary>The brood frames from which a hive without supers is at risk of swarming.</summary>
    public const int SwarmBroodFrames = 8;

    /// <summary>The remaining swarm cells from which a hive is at risk of swarming.</summary>
    public const int SwarmCellsThreshold = 1;

    /// <summary>The strength score up to which a colony is weak.</summary>
    public const int WeakStrengthScore = 2;

    /// <summary>The queen age in years from which she is considered old.</summary>
    public const int OldQueenYears = 3;

    /// <summary>The first day ("MM-dd") of the annual census window.</summary>
    public const string CensusWindowStart = "11-01";

    /// <summary>The last day ("MM-dd") of the annual census window.</summary>
    public const string CensusWindowEnd = "12-31";

    /// <summary>The Swiss reduced VAT rate in percent.</summary>
    public const decimal SwissReducedRate = 2.6m;

    /// <summary>The Swiss standard VAT rate in percent.</summary>
    public const decimal SwissStandardRate = 8.1m;

    /// <summary>The annual turnover in EUR above which the Italian art. 34 exemption no longer applies.</summary>
    public const decimal ItalianExemptionThreshold = 7000m;

    /// <summary>Gets the product kinds sold at the Swiss reduced rate.</summary>
    public static IReadOnlyList<string> SwissReducedKinds { get; } = ["honey", "propolis", "royal_jelly", "live_bees"];

    /// <summary>Gets the Italian compensation percentages of art. 34 DPR 633/72 by product kind.</summary>
    public static IReadOnlyDictionary<string, decimal> ItalianCompensationRates { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["honey"] = 8.8m,
        ["beeswax"] = 8.8m,
        ["propolis"] = 8.8m,
        ["royal_jelly"] = 8.8m,
        ["live_bees"] = 8.8m,
    };

    /// <summary>Gets the Italian ordinary VAT rates by product kind.</summary>
    public static IReadOnlyDictionary<string, decimal> ItalianOrdinaryRates { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["honey"] = 10m,
        ["beeswax"] = 22m,
        ["propolis"] = 10m,
        ["royal_jelly"] = 10m,
        ["live_bees"] = 10m,
        ["non_food"] = 22m,
    };
}
