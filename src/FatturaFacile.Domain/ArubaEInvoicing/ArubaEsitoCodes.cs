// <copyright file="ArubaEsitoCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The answers of the buyer to a received invoice (esito committente).</summary>
public static class ArubaEsitoCodes
{
    /// <summary>The invoice is accepted.</summary>
    public const string Accepted = "EC01";

    /// <summary>The invoice is refused; a description is required.</summary>
    public const string Refused = "EC02";

    /// <summary>Gets every code.</summary>
    public static IReadOnlyList<string> All { get; } = [Accepted, Refused];
}
