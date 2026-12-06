// <copyright file="SbcOpportunityForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Opportunities;

/// <summary>
/// A opportunity forecast, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="LeadId">The lead identifier.</param>
/// <param name="OpportunityCode">The opportunity code.</param>
/// <param name="Title">The title.</param>
/// <param name="KanbanStage">The kanban stage.</param>
/// <param name="WinProbabilityPct">The win probability percentage.</param>
/// <param name="GrossAmount">The gross amount.</param>
/// <param name="WeightedAmount">The weighted amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ForecastCategory">The forecast category.</param>
/// <param name="SalesQuotaTarget">The sales quota target.</param>
/// <param name="QuotaAttainmentPct">The quota attainment percentage.</param>
/// <param name="OwnerName">The owner name.</param>
/// <param name="ExpectedCloseDate">The expected close date.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcOpportunityForecastDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? LeadId,
    string OpportunityCode,
    string Title,
    string KanbanStage,
    [property: FixedScaleDecimal(2)] decimal WinProbabilityPct,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal WeightedAmount,
    string Currency,
    string ForecastCategory,
    [property: FixedScaleDecimal(2)] decimal SalesQuotaTarget,
    [property: FixedScaleDecimal(2)] decimal QuotaAttainmentPct,
    string? OwnerName,
    DateOnly? ExpectedCloseDate,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
