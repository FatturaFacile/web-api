// <copyright file="SignalMapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>A signal mapping.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MachineId">The machine.</param>
/// <param name="GatewayId">The gateway.</param>
/// <param name="Protocol">The protocol.</param>
/// <param name="SourceKey">The node, topic filter or register.</param>
/// <param name="Signal">The machine signal.</param>
/// <param name="DataType">The register data type.</param>
/// <param name="WordOrder">The word order.</param>
/// <param name="ScaleFactor">The factor.</param>
/// <param name="OffsetValue">The offset.</param>
/// <param name="ValuePath">The path of the value.</param>
/// <param name="StateMap">The raw value to state map.</param>
/// <param name="Unit">The unit.</param>
/// <param name="IsActive">Whether it is used.</param>
public sealed record SignalMapDto(
    Guid Id,
    Guid MachineId,
    Guid? GatewayId,
    string Protocol,
    string SourceKey,
    string Signal,
    string? DataType,
    string WordOrder,
    decimal ScaleFactor,
    decimal OffsetValue,
    string? ValuePath,
    IReadOnlyDictionary<string, string>? StateMap,
    string? Unit,
    bool IsActive)
{
    /// <summary>Projects a mapping.</summary>
    /// <param name="map">The mapping.</param>
    /// <returns>The projection.</returns>
    public static SignalMapDto From(ManufacturingMachineSignalMap map)
    {
        ArgumentNullException.ThrowIfNull(map);
        return new SignalMapDto(map.Id, map.MachineId, map.GatewayId, map.Protocol, map.SourceKey, map.Signal, map.DataType, map.WordOrder, map.ScaleFactor, map.OffsetValue, map.ValuePath, SignalStateMap.Read(map.StateMap), map.Unit, map.IsActive);
    }
}
