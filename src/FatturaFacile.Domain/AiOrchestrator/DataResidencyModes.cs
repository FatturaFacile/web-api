// <copyright file="DataResidencyModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// Where the data of a company may be processed (Laravel "DataResidencyMode").
/// </summary>
public static class DataResidencyModes
{
    /// <summary>The longest mode name.</summary>
    public const int MaxLength = 40;

    /// <summary>Any provider may be used.</summary>
    public const string CloudAllowed = "CloudAllowed";

    /// <summary>A hosted provider needs an explicit (regional) endpoint; local servers are always allowed.</summary>
    public const string EuChRegionOnly = "EuChRegionOnly";

    /// <summary>Only local servers are allowed.</summary>
    public const string StrictLocalOnPremiseOnly = "StrictLocalOnPremiseOnly";

    /// <summary>Gets every mode, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } = [CloudAllowed, EuChRegionOnly, StrictLocalOnPremiseOnly];

    /// <summary>Determines whether a value is a mode.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a mode.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>Determines whether a mode allows a provider.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="provider">The provider.</param>
    /// <param name="explicitEndpoint">The endpoint the policy sets, or <see langword="null"/> for the public host of the vendor.</param>
    /// <returns><see langword="true"/> when the provider may process the data.</returns>
    public static bool Allows(string mode, string provider, string? explicitEndpoint) => mode switch
    {
        CloudAllowed => true,
        EuChRegionOnly => OrchestratorProviders.IsLocal(provider) || !string.IsNullOrWhiteSpace(explicitEndpoint),
        StrictLocalOnPremiseOnly => OrchestratorProviders.IsLocal(provider),
        _ => false,
    };
}
