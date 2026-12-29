// <copyright file="BondedAutoRegisterFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An API that registers MRN lots at once when customs accepts an import.
/// </summary>
public sealed class BondedAutoRegisterFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["BondedWarehouses:AutoRegisterFromCustoms"] = "true";
        settings["BondedWarehouses:AutoRegisterVatRatePercent"] = "8.1";
    }
}
