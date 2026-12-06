// <copyright file="StoreOpportunityForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Opportunities;

/// <summary>
/// Stores an opportunity and its forecast ("POST /api/v1/sales-bounded-context/opportunities").
/// </summary>
public sealed record StoreOpportunityForecastCommand : ICommand<SbcOpportunityForecastDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the lead identifier.
    /// </summary>
    public Optional<Guid?> LeadId { get; init; }

    /// <summary>
    /// Gets the opportunity code.
    /// </summary>
    public Optional<string?> OpportunityCode { get; init; }

    /// <summary>
    /// Gets the title (required).
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the kanban stage (required).
    /// </summary>
    public Optional<string?> KanbanStage { get; init; }

    /// <summary>
    /// Gets the win probability percentage.
    /// </summary>
    public Optional<decimal?> WinProbabilityPct { get; init; }

    /// <summary>
    /// Gets the gross amount (required).
    /// </summary>
    public Optional<decimal?> GrossAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the forecast category.
    /// </summary>
    public Optional<string?> ForecastCategory { get; init; }

    /// <summary>
    /// Gets the sales quota target.
    /// </summary>
    public Optional<decimal?> SalesQuotaTarget { get; init; }

    /// <summary>
    /// Gets the owner name.
    /// </summary>
    public Optional<string?> OwnerName { get; init; }

    /// <summary>
    /// Gets the expected close date.
    /// </summary>
    public Optional<DateOnly?> ExpectedCloseDate { get; init; }
}
