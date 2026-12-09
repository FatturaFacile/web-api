// <copyright file="AdventureParksPublicFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that lets the anonymous waiver routes be called as often as a test class needs.
/// </summary>
public sealed class AdventureParksPublicFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["RateLimiting:ParkWaiverPermitsPerMinute"] = "10000";
    }
}
