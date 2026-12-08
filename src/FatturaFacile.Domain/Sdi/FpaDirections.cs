// <copyright file="FpaDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The directions of an electronic invoice envelope.
/// </summary>
public static class FpaDirections
{
    /// <summary>A file issued by the tenant.</summary>
    public const string Outbound = "outbound";

    /// <summary>A file received from a supplier.</summary>
    public const string Inbound = "inbound";

    /// <summary>
    /// Gets every direction.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Outbound, Inbound];
}
