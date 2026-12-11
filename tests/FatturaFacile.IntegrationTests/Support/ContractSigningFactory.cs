// <copyright file="ContractSigningFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An API host whose public signing pages are not throttled, so that a test can open a link as often as it needs.
/// </summary>
public sealed class ContractSigningFactory : ApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        base.ConfigureSettings(settings);
        settings["RateLimiting:QuoteSignaturePermitsPerMinute"] = "100000";
    }
}
