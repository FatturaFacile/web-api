// <copyright file="SignatureThrottledFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that allows two requests a minute on the public signing routes and two on the routes that send or check a code.
/// </summary>
public sealed class SignatureThrottledFactory : SignatureFactory
{
    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["RateLimiting:ElectronicSignaturePortalPermitsPerMinute"] = "2";
        settings["RateLimiting:ElectronicSignatureChallengePermitsPerMinute"] = "2";
        settings["RateLimiting:ElectronicSignatureWebhookPermitsPerMinute"] = "2";
    }
}
