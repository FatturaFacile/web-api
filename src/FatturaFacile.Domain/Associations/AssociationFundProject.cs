// <copyright file="AssociationFundProject.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A fund of the association with its own purpose.</summary>
public sealed class AssociationFundProject : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company that owns the row.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the fund type.</summary>
    public string FundType { get; set; } = "temporarily_restricted";

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the target amount.</summary>
    public decimal? TargetAmount { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly? StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the fund is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
