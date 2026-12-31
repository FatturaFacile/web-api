// <copyright file="AssociationSportContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A contract of a sport collaborator ("assoc_sport_contracts").</summary>
public sealed class AssociationSportContract : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the collaborator identifier.</summary>
    public Guid CollaboratorId { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the agreed amount.</summary>
    public decimal? AgreedAmount { get; set; }

    /// <summary>Gets or sets the period of the amount.</summary>
    public string? AgreedPeriod { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the status ("active", "ended").</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the storage disk of the document.</summary>
    public string? Disk { get; set; }

    /// <summary>Gets or sets the storage path of the document.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the file name of the document.</summary>
    public string? OriginalName { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
