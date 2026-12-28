// <copyright file="CensusDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// The annual overwintering census declaration of a year and country: a snapshot of hives and nuclei per apiary
/// ("bee_census_declarations").
/// </summary>
public sealed class CensusDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the census year.</summary>
    public int CensusYear { get; set; }

    /// <summary>Gets or sets the country code ("IT" or "CH").</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the status ("draft" or "submitted").</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the first day of the census window.</summary>
    public DateOnly WindowStart { get; set; }

    /// <summary>Gets or sets the last day of the census window.</summary>
    public DateOnly WindowEnd { get; set; }

    /// <summary>Gets or sets the number of productive hives.</summary>
    public int TotalHives { get; set; }

    /// <summary>Gets or sets the number of nuclei.</summary>
    public int TotalNuclei { get; set; }

    /// <summary>Gets or sets the JSON array with the figures per apiary.</summary>
    public string SnapshotJson { get; set; } = "[]";

    /// <summary>Gets or sets the generation time (UTC).</summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>Gets or sets the submission time (UTC).</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the reference of the submission.</summary>
    public string? SubmissionReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
