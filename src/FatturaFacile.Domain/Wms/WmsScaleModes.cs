// <copyright file="WmsScaleModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// How a packing station reads its scale (Laravel "ScaleMode").
/// </summary>
public static class WmsScaleModes
{
    /// <summary>The operator types the weight.</summary>
    public const string Manual = "manual";

    /// <summary>A bridge on the workbench pushes the weight.</summary>
    public const string SerialBridge = "serial_bridge";

    /// <summary>The server reads the weight from a scale on the network.</summary>
    public const string NetworkTcp = "network_tcp";

    /// <summary>The weight is the one computed from the items.</summary>
    public const string Theoretical = "theoretical";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual, SerialBridge, NetworkTcp, Theoretical];
}
