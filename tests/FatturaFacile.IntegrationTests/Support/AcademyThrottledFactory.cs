// <copyright file="AcademyThrottledFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host that allows two certificate verifications per minute.
/// </summary>
public sealed class AcademyThrottledFactory : ApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["RateLimiting:AcademyVerificationPermitsPerMinute"] = "2";
    }
}
