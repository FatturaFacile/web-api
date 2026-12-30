// <copyright file="EliminationJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>A consolidation journal: automatic elimination or manual adjustment.</summary>
public sealed class EliminationJournal : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the phase.</summary>
    public string Phase { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the description.</summary>
    public string? DescriptionKey { get; set; }

    /// <summary>Gets or sets the parameters of the description as JSON.</summary>
    public string? DescriptionParamsJson { get; set; }

    /// <summary>Gets or sets a value indicating whether a run generated it.</summary>
    public bool IsAutomatic { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Rationale { get; set; }

    /// <summary>Gets or sets the main entity.</summary>
    public Guid? NodeId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
