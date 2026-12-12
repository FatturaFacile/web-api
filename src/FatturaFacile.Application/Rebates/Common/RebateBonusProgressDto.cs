// <copyright file="RebateBonusProgressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// How far the spend is from the target of a fixed bonus.
/// </summary>
/// <param name="Target">The target.</param>
/// <param name="Bonus">The bonus.</param>
/// <param name="Reached">Whether the target is reached.</param>
/// <param name="DistanceToTarget">The spend missing to the target.</param>
/// <param name="ProgressPercent">The progress, 0 to 100.</param>
public sealed record RebateBonusProgressDto(
    decimal Target,
    decimal Bonus,
    bool Reached,
    decimal DistanceToTarget,
    decimal ProgressPercent);
