// <copyright file="ListRpAllocationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the allocations that overlap a window, with the overload flag and the peak load of each.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Window">The window: from, to, employees, project and booking type.</param>
public sealed record ListRpAllocationsQuery(GridRequest Grid, RpWindow Window) : IQuery<GridResult<RpAllocationDto>>;
