// <copyright file="SignatureJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The legal frameworks a signature is made under.</summary>
public static class SignatureJurisdictions
{
    /// <summary>European eIDAS regulation.</summary>
    public const string Eidas = "eIDAS";

    /// <summary>Swiss ZertES law.</summary>
    public const string Zertes = "ZertES";

    /// <summary>Both frameworks.</summary>
    public const string Dual = "DUAL";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Eidas, Zertes, Dual];
}
