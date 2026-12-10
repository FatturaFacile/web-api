// <copyright file="ClmSignatureJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The e-signature jurisdictions.
/// </summary>
public static class ClmSignatureJurisdictions
{
    /// <summary>The value "eIDAS".</summary>
    public const string Eidas = "eIDAS";

    /// <summary>The value "ZertES".</summary>
    public const string ZertEs = "ZertES";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Eidas, ZertEs];
}
