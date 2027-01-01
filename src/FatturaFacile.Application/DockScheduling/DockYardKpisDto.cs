// <copyright file="DockYardKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The counters of the yard board.</summary>
/// <param name="WaitingCount">The waiting count.</param>
/// <param name="AtDockCount">The at dock count.</param>
/// <param name="ExpectedToday">The expected today.</param>
/// <param name="LateArrivals">The late arrivals.</param>
/// <param name="OverGraceCount">The over grace count.</param>
public sealed record DockYardKpisDto(
    int WaitingCount, int AtDockCount, int ExpectedToday, int LateArrivals, int OverGraceCount);
