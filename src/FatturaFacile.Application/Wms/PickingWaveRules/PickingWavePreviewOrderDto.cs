// <copyright file="PickingWavePreviewOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// A sales order a simulated wave would take.
/// </summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="Customer">The name of the customer.</param>
/// <param name="Lines">The open lines of the order.</param>
/// <param name="Units">The units the stock can supply (four decimals).</param>
/// <param name="WeightKg">The weight of what is still to ship (three decimals).</param>
/// <param name="Shortages">The lines the stock cannot fully supply.</param>
public sealed record PickingWavePreviewOrderDto(
    Guid SalesOrderId,
    string OrderNumber,
    string Customer,
    int Lines,
    string Units,
    string WeightKg,
    IReadOnlyList<PickingWaveShortageDto> Shortages);
