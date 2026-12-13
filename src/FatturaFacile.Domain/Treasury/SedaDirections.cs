// <copyright file="SedaDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The directions of a SEDA message.</summary>
public static class SedaDirections
{
    /// <summary>Sent to the debtor bank.</summary>
    public const string Outbound = "outbound";

    /// <summary>Received from the debtor bank.</summary>
    public const string Inbound = "inbound";
}
