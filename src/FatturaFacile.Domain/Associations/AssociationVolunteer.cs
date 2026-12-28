// <copyright file="AssociationVolunteer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A volunteer of the association.</summary>
public sealed class AssociationVolunteer : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the activity.</summary>
    public string Activity { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartedOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndedOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the volunteering is occasional.</summary>
    public bool IsOccasional { get; set; }

    /// <summary>Gets or sets the insurer.</summary>
    public string? Insurer { get; set; }

    /// <summary>Gets or sets the insurance policy.</summary>
    public string? InsurancePolicy { get; set; }

    /// <summary>Gets or sets the end of the insurance coverage.</summary>
    public DateOnly? InsuranceExpiresOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
