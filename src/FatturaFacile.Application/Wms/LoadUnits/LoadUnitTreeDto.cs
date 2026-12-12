// <copyright file="LoadUnitTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// A load unit with its content and the units nested in it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Lpn">The license plate.</param>
/// <param name="Sscc">The SSCC.</param>
/// <param name="ContainerType">The container type.</param>
/// <param name="Status">The status.</param>
/// <param name="Bin">The bin.</param>
/// <param name="Metrics">The rolled up figures of the unit.</param>
/// <param name="Items">The lines of the unit itself.</param>
/// <param name="Children">The nested units, by license plate.</param>
public sealed record LoadUnitTreeDto(
    Guid Id,
    string Lpn,
    string? Sscc,
    string ContainerType,
    string Status,
    LoadUnitBinDto? Bin,
    LoadUnitMetricsDto Metrics,
    IReadOnlyList<LoadUnitContentDto> Items,
    IReadOnlyList<LoadUnitTreeDto> Children);
