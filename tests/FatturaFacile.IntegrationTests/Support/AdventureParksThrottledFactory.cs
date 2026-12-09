// <copyright file="AdventureParksThrottledFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that allows two requests per minute to the anonymous waiver routes.
/// </summary>
public sealed class AdventureParksThrottledFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["RateLimiting:ParkWaiverPermitsPerMinute"] = "2";
    }
}
