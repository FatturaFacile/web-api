// <copyright file="SalesTargetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// A sales target, as the invoicing API returns it (the amount is a decimal string, as the Laravel API sends it).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="SalesRepresentativeId">The representative the target is set for.</param>
/// <param name="SalesTeamId">The team the target is set for.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="TargetAmount">The net sales expected.</param>
/// <param name="Currency">The currency of the target.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record SalesTargetDto(
    Guid Id,
    Guid? SalesRepresentativeId,
    Guid? SalesTeamId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    [property: FixedScaleDecimal(2)] decimal TargetAmount,
    string Currency,
    DateTime? CreatedAt);
