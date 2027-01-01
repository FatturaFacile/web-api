// <copyright file="CrmQuotaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>A sales quota with its attainment.</summary>
/// <param name="Id">The id.</param>
/// <param name="UserId">The representative.</param>
/// <param name="TerritoryId">The territory.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="TargetAmount">The target.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Attainment">The attainment.</param>
public sealed record CrmQuotaDto(
    Guid Id,
    Guid UserId,
    Guid? TerritoryId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string TargetAmount,
    string Currency,
    string? Notes,
    CrmQuotaAttainmentDto Attainment);
