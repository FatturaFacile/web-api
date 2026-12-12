// <copyright file="PickingWaveRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// A picking wave rule (Laravel "PickingWaveRuleResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Name">The name.</param>
/// <param name="Code">The code.</param>
/// <param name="IsActive">Whether the rule can be used.</param>
/// <param name="Priority">The priority.</param>
/// <param name="CarrierIds">The carriers.</param>
/// <param name="CutoffTime">The cut-off time ("HH:mm").</param>
/// <param name="DeliveryPriority">The delivery priority.</param>
/// <param name="ShippingZone">The shipping zone.</param>
/// <param name="CountryCodes">The destination countries.</param>
/// <param name="PostalCodePrefixes">The destination postal code prefixes.</param>
/// <param name="SingleLineOnly">Whether only single-line orders are picked.</param>
/// <param name="MaxOrdersPerWave">The most orders of a wave.</param>
/// <param name="MaxLinesPerWave">The most lines of a wave.</param>
/// <param name="MaxTotalWeightKg">The heaviest wave, in kilograms.</param>
/// <param name="DefaultPickingStrategy">The picking strategy.</param>
/// <param name="AutoRelease">Whether a wave of the rule is released at once.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record PickingWaveRuleDto(
    Guid Id,
    Guid WarehouseId,
    string Name,
    string Code,
    bool IsActive,
    int Priority,
    IReadOnlyList<Guid> CarrierIds,
    string? CutoffTime,
    string DeliveryPriority,
    string? ShippingZone,
    IReadOnlyList<string> CountryCodes,
    IReadOnlyList<string> PostalCodePrefixes,
    bool SingleLineOnly,
    int? MaxOrdersPerWave,
    int? MaxLinesPerWave,
    decimal? MaxTotalWeightKg,
    string DefaultPickingStrategy,
    bool AutoRelease,
    string? Notes,
    WmsRefDto? Warehouse,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
