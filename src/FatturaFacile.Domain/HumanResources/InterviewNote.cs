// <copyright file="InterviewNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The note of an interviewer about a candidate; the text is stored protected.</summary>
public sealed class InterviewNote : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the application.</summary>
    public Guid JobApplicationId { get; set; }

    /// <summary>Gets or sets the user who wrote the note.</summary>
    public Guid? InterviewerId { get; set; }

    /// <summary>Gets or sets the instant of the interview.</summary>
    public DateTime? InterviewedAt { get; set; }

    /// <summary>Gets or sets the rating, from 1 to 5.</summary>
    public int? Rating { get; set; }

    /// <summary>Gets or sets the note, protected before it is stored.</summary>
    public string Note { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
