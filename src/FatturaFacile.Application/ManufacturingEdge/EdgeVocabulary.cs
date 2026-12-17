// <copyright file="EdgeVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge;

/// <summary>The values accepted by the edge endpoints.</summary>
public static class EdgeVocabulary
{
    /// <summary>The OPC UA protocol.</summary>
    public const string OpcUa = "opcua";

    /// <summary>The MQTT protocol.</summary>
    public const string Mqtt = "mqtt";

    /// <summary>The Modbus protocol.</summary>
    public const string Modbus = "modbus";

    /// <summary>Gets the protocols.</summary>
    public static IReadOnlyList<string> Protocols { get; } = [OpcUa, Mqtt, Modbus];

    /// <summary>Gets the numeric signals.</summary>
    public static IReadOnlyList<string> NumericSignals { get; } = ["piece_count", "spindle_speed", "energy_kwh", "power_kw"];

    /// <summary>Gets the machine signals.</summary>
    public static IReadOnlyList<string> Signals { get; } = ["state", .. NumericSignals];

    /// <summary>Gets the register data types.</summary>
    public static IReadOnlyList<string> DataTypes { get; } = ["bool", "int16", "uint16", "int32", "uint32", "float32"];

    /// <summary>Gets the word orders of two registers.</summary>
    public static IReadOnlyList<string> WordOrders { get; } = ["big", "little"];

    /// <summary>Gets the machine states.</summary>
    public static IReadOnlyList<string> States { get; } = ["RUNNING", "SETUP", "IDLE", "FAULT", "MAINTENANCE"];
}
