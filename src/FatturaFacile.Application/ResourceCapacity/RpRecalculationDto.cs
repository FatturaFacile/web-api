// <copyright file="RpRecalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The outcome of a snapshot recalculation.</summary>
/// <param name="Weeks">The weeks of the window.</param>
/// <param name="Snapshots">The snapshots written.</param>
public sealed record RpRecalculationDto(int Weeks, int Snapshots);
