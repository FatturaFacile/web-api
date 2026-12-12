// <copyright file="LoadUnitLabelPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The data printed on a load unit label.
/// </summary>
/// <param name="Sscc">The SSCC.</param>
/// <param name="Lpn">The license plate.</param>
/// <param name="ContainerType">The container type.</param>
/// <param name="Bin">The bin code, "-" when none.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="Items">The first content lines.</param>
/// <param name="Seal">The seal number.</param>
public sealed record LoadUnitLabelPayload(
    string Sscc,
    string Lpn,
    string ContainerType,
    string Bin,
    decimal GrossWeightKg,
    decimal NetWeightKg,
    IReadOnlyList<string> Items,
    string Seal);
