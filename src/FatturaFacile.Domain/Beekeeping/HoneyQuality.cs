// <copyright file="HoneyQuality.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// Moisture and HMF of a honey batch with their status against the statutory ceilings.
/// The status is "ok", "warning", "critical" or "unknown".
/// </summary>
/// <param name="MoisturePct">The moisture in percent.</param>
/// <param name="HmfMgKg">The HMF in mg/kg.</param>
public sealed record HoneyQuality(decimal? MoisturePct, decimal? HmfMgKg)
{
    private const string Unknown = "unknown";
    private const string Critical = "critical";
    private const string Warning = "warning";
    private const string Ok = "ok";

    /// <summary>Gets the moisture status.</summary>
    public string MoistureStatus => MoisturePct switch
    {
        null => Unknown,
        > BeekeepingParameters.MoistureLimit => Critical,
        > BeekeepingParameters.MoistureWarning => Warning,
        _ => Ok,
    };

    /// <summary>Gets the HMF status.</summary>
    public string HmfStatus => HmfMgKg switch
    {
        null => Unknown,
        > BeekeepingParameters.HmfLimit => Critical,
        >= BeekeepingParameters.HmfWarning => Warning,
        _ => Ok,
    };

    /// <summary>Gets a value indicating whether the honey may be sold as honey.</summary>
    public bool IsMarketable =>
        !string.Equals(MoistureStatus, Critical, StringComparison.Ordinal) && !string.Equals(HmfStatus, Critical, StringComparison.Ordinal);

    /// <summary>Gets the warning codes ("moisture_warning", "hmf_critical", ...).</summary>
    /// <returns>The codes.</returns>
    public IReadOnlyList<string> GetWarnings() =>
    [
        .. new[] { (Parameter: "moisture", Status: MoistureStatus), (Parameter: "hmf", Status: HmfStatus) }
            .Where(p => string.Equals(p.Status, Warning, StringComparison.Ordinal) || string.Equals(p.Status, Critical, StringComparison.Ordinal))
            .Select(p => $"{p.Parameter}_{p.Status}"),
    ];
}
