// <copyright file="AssociationVolunteerTraining.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A training completed by a volunteer ("assoc_volunteer_trainings").</summary>
public sealed class AssociationVolunteerTraining : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the volunteer identifier.</summary>
    public Guid VolunteerId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the completion day.</summary>
    public DateOnly CompletedOn { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
