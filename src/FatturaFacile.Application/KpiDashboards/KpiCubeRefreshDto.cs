// <copyright file="KpiCubeRefreshDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The outcome of a refresh request.</summary>
/// <param name="Refreshed">Whether the cubes were refreshed.</param>
/// <param name="Debounced">Whether the request was folded into a recent one.</param>
/// <param name="CacheVersion">The data version of the company.</param>
public sealed record KpiCubeRefreshDto(bool Refreshed, bool Debounced, long CacheVersion);
