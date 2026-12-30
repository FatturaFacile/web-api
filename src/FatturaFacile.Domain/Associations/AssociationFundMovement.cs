// <copyright file="AssociationFundMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An allocation to or a release from a fund that is not a donation.</summary>
public sealed class AssociationFundMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company that owns the row.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fund.</summary>
    public Guid FundProjectId { get; set; }

    /// <summary>Gets or sets the direction (inflow or outflow).</summary>
    public string Direction { get; set; } = "inflow";

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the day of the movement.</summary>
    public DateOnly MovedOn { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of source document.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the source document.</summary>
    public Guid? SourceId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
