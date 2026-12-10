// <copyright file="SupportBootstrapThrottledApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A bootstrap host that allows two requests per minute.
/// </summary>
public sealed class SupportBootstrapThrottledApiFactory : SupportBootstrapApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        base.ConfigureSettings(settings);
        settings["RateLimiting:SupportBootstrapPermitsPerMinute"] = "2";
    }
}
