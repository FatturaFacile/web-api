// <copyright file="AssociationSportCollaborator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A sport collaborator ("assoc_sport_collaborators").</summary>
public sealed class AssociationSportCollaborator : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the role.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the qualification.</summary>
    public string? Qualification { get; set; }

    /// <summary>Gets or sets the discipline identifier.</summary>
    public Guid? DisciplineId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the insurer.</summary>
    public string? Insurer { get; set; }

    /// <summary>Gets or sets the policy number.</summary>
    public string? InsurancePolicy { get; set; }

    /// <summary>Gets or sets the insurance expiry.</summary>
    public DateOnly? InsuranceExpiresOn { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
