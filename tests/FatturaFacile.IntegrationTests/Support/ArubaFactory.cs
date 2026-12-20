// <copyright file="ArubaFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>An <see cref="ApiFactory"/> with a small limit for the files sent to Aruba.</summary>
public sealed class ArubaFactory : ApiFactory
{
    /// <summary>The largest file the tests may send, in bytes.</summary>
    public const int MaxFileBytes = 1024;

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["ArubaEInvoicing:MaxFileBytes"] = MaxFileBytes.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
