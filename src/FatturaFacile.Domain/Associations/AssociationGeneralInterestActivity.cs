// <copyright file="AssociationGeneralInterestActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A general interest or secondary activity of the statute ("assoc_general_interest_activities").</summary>
public sealed class AssociationGeneralInterestActivity : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind ("general_interest", "secondary").</summary>
    public string Kind { get; set; } = "general_interest";

    /// <summary>Gets or sets the legal reference.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the clause of the statute.</summary>
    public string? StatuteClause { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets a value indicating whether the activity is carried out.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
