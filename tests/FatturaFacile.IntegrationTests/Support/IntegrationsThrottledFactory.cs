// <copyright file="IntegrationsThrottledFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with a very low limit per API key.</summary>
public sealed class IntegrationsThrottledFactory : ApiFactory
{
    /// <summary>The requests per minute of a key.</summary>
    public const int Limit = 2;

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["ApiKeys:RateLimitPerMinute"] = "2";
    }
}
