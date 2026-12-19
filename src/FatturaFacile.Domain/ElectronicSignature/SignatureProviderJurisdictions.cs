// <copyright file="SignatureProviderJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The territories a signature provider configuration is valid for.</summary>
public static class SignatureProviderJurisdictions
{
    /// <summary>Switzerland (ZertES).</summary>
    public const string Ch = "CH";

    /// <summary>The European Union (eIDAS).</summary>
    public const string Eu = "EU";

    /// <summary>Both.</summary>
    public const string Both = "BOTH";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Ch, Eu, Both];

    /// <summary>Tells whether a provider configuration can serve an envelope of a legal framework.</summary>
    /// <param name="providerJurisdiction">The territory of the configuration.</param>
    /// <param name="envelopeJurisdiction">The legal framework of the envelope, see <see cref="SignatureJurisdictions"/>.</param>
    /// <returns>True when the configuration covers the framework; a dual framework needs a configuration for both.</returns>
    public static bool Covers(string providerJurisdiction, string envelopeJurisdiction) => providerJurisdiction switch
    {
        Both => true,
        Eu => string.Equals(envelopeJurisdiction, SignatureJurisdictions.Eidas, StringComparison.Ordinal),
        Ch => string.Equals(envelopeJurisdiction, SignatureJurisdictions.Zertes, StringComparison.Ordinal),
        _ => false,
    };
}
