// <copyright file="GetRpHeatmapQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The capacity heatmap of a window, computed live from the contracts, calendars, leave and allocations.</summary>
/// <param name="Window">The window: from (today when absent), to (eleven weeks later when absent), granularity, department and employees.</param>
public sealed record GetRpHeatmapQuery(RpWindow Window) : IQuery<RpHeatmapDto>;
