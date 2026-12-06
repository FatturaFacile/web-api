// <copyright file="SbcOpportunityForecast.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A opportunity forecast of the sales bounded context (table "sbc_opportunity_forecasts").
/// </summary>
public sealed class SbcOpportunityForecast : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the lead identifier.
    /// </summary>
    public Guid? LeadId { get; init; }

    /// <summary>
    /// Gets the opportunity code.
    /// </summary>
    public string OpportunityCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the kanban stage.
    /// </summary>
    public string KanbanStage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the win probability percentage.
    /// </summary>
    public decimal WinProbabilityPct { get; init; }

    /// <summary>
    /// Gets the gross amount.
    /// </summary>
    public decimal GrossAmount { get; init; }

    /// <summary>
    /// Gets the weighted amount.
    /// </summary>
    public decimal WeightedAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the forecast category.
    /// </summary>
    public string ForecastCategory { get; init; } = string.Empty;

    /// <summary>
    /// Gets the sales quota target.
    /// </summary>
    public decimal SalesQuotaTarget { get; init; }

    /// <summary>
    /// Gets the quota attainment percentage.
    /// </summary>
    public decimal QuotaAttainmentPct { get; init; }

    /// <summary>
    /// Gets the owner name.
    /// </summary>
    public string? OwnerName { get; init; }

    /// <summary>
    /// Gets the expected close date.
    /// </summary>
    public DateOnly? ExpectedCloseDate { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
