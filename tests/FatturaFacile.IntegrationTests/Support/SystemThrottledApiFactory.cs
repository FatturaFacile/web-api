// <copyright file="SystemThrottledApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that allows two sensitive system requests per minute.
/// </summary>
public sealed class SystemThrottledApiFactory : SystemApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        base.ConfigureSettings(settings);
        settings["RateLimiting:SensitiveSystemPermitsPerMinute"] = "2";
    }
}
