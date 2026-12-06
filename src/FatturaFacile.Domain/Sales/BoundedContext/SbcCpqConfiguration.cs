// <copyright file="SbcCpqConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A technical CPQ configuration of the sales bounded context (table "sbc_cpq_configurations").
/// </summary>
public sealed class SbcCpqConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the quote identifier.
    /// </summary>
    public Guid? QuoteId { get; init; }

    /// <summary>
    /// Gets the configuration code.
    /// </summary>
    public string ConfigurationCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the product family.
    /// </summary>
    public string ProductFamily { get; init; } = string.Empty;

    /// <summary>
    /// Gets the selected options.
    /// </summary>
    public string? SelectedOptions { get; init; }

    /// <summary>
    /// Gets the compatibility rules evaluated.
    /// </summary>
    public string? CompatibilityRulesEvaluated { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the has constraint conflict applies.
    /// </summary>
    public bool HasConstraintConflict { get; init; }

    /// <summary>
    /// Gets the conflict messages.
    /// </summary>
    public string? ConflictMessages { get; init; }

    /// <summary>
    /// Gets the super BOM items.
    /// </summary>
    public string? SuperBomItems { get; init; }

    /// <summary>
    /// Gets the routing operations.
    /// </summary>
    public string? RoutingOperations { get; init; }

    /// <summary>
    /// Gets the total BOM cost.
    /// </summary>
    public decimal TotalBomCost { get; init; }

    /// <summary>
    /// Gets the configured list price.
    /// </summary>
    public decimal ConfiguredListPrice { get; init; }

    /// <summary>
    /// Gets the net configured price.
    /// </summary>
    public decimal NetConfiguredPrice { get; init; }

    /// <summary>
    /// Gets the calculated margin percentage.
    /// </summary>
    public decimal CalculatedMarginPct { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
