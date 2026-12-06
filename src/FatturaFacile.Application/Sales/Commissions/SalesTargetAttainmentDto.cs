// <copyright file="SalesTargetAttainmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// A sales target against what was invoiced in its period (the amounts are decimal strings, as the Laravel API sends them).
/// </summary>
/// <param name="TargetId">The target.</param>
/// <param name="OwnerType">"agent" for a representative target, "team" for a team target.</param>
/// <param name="OwnerId">The representative or the team.</param>
/// <param name="OwnerName">The name of the representative or of the team.</param>
/// <param name="PeriodStart">The first day of the period of the target.</param>
/// <param name="PeriodEnd">The last day of the period of the target.</param>
/// <param name="Currency">The currency of the target.</param>
/// <param name="TargetAmount">The net sales expected.</param>
/// <param name="ActualAmount">The net sales of the owner in the period and the currency of the target.</param>
/// <param name="AttainmentPercent">The share of the target reached; <see langword="null"/> when the target is not positive.</param>
public sealed record SalesTargetAttainmentDto(
    Guid TargetId,
    string OwnerType,
    Guid? OwnerId,
    string? OwnerName,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TargetAmount,
    [property: FixedScaleDecimal(2)] decimal ActualAmount,
    [property: FixedScaleDecimal(2)] decimal? AttainmentPercent);
