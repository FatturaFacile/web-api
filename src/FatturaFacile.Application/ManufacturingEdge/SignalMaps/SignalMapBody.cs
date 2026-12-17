// <copyright file="SignalMapBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>The fields of a signal mapping as sent by the client.</summary>
public sealed record SignalMapBody
{
    /// <summary>Gets the machine.</summary>
    public Guid? MachineId { get; init; }

    /// <summary>Gets the gateway.</summary>
    public Guid? GatewayId { get; init; }

    /// <summary>Gets the protocol.</summary>
    public string? Protocol { get; init; }

    /// <summary>Gets the node, topic filter or register.</summary>
    public string? SourceKey { get; init; }

    /// <summary>Gets the machine signal.</summary>
    public string? Signal { get; init; }

    /// <summary>Gets the register data type.</summary>
    public string? DataType { get; init; }

    /// <summary>Gets the word order.</summary>
    public string? WordOrder { get; init; }

    /// <summary>Gets the factor.</summary>
    public decimal? ScaleFactor { get; init; }

    /// <summary>Gets the offset.</summary>
    public decimal? OffsetValue { get; init; }

    /// <summary>Gets the path of the value.</summary>
    public string? ValuePath { get; init; }

    /// <summary>Gets the raw value to state map.</summary>
    public IReadOnlyDictionary<string, string>? StateMap { get; init; }

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets a value indicating whether the mapping is used.</summary>
    public bool? IsActive { get; init; }
}
