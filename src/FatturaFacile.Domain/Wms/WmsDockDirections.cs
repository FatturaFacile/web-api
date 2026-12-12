// <copyright file="WmsDockDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The directions a dock door can serve (Laravel "WmsDockDoor::Directions").
/// </summary>
public static class WmsDockDirections
{
    /// <summary>Goods are received through the door.</summary>
    public const string Inbound = "inbound";

    /// <summary>Goods are shipped through the door.</summary>
    public const string Outbound = "outbound";

    /// <summary>The door serves both directions.</summary>
    public const string Both = "both";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Inbound, Outbound, Both];
}
