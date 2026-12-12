// <copyright file="OverviewTrendDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The shipments dispatched in one day.
/// </summary>
/// <param name="Date">The day ("yyyy-MM-dd").</param>
/// <param name="Shipments">The shipments dispatched.</param>
public sealed record OverviewTrendDto(string Date, int Shipments);
