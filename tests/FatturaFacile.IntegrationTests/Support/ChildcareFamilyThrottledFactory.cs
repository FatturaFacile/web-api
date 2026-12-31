// <copyright file="ChildcareFamilyThrottledFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that allows two childcare family portal requests per minute.
/// </summary>
public sealed class ChildcareFamilyThrottledFactory : ApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["RateLimiting:ChildcareFamilyPermitsPerMinute"] = "2";
    }
}
