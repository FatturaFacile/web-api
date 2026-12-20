// <copyright file="PreservationPeriodicCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>A periodic check of a sealed batch.</summary>
public sealed class PreservationPeriodicCheck : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the batch that was checked.</summary>
    public Guid BatchId { get; set; }

    /// <summary>Gets or sets the kind of check.</summary>
    public string CheckType { get; set; } = PreservationCheckTypes.Integrity;

    /// <summary>Gets or sets a value indicating whether the batch passed.</summary>
    public bool Passed { get; set; }

    /// <summary>Gets or sets how many files were checked.</summary>
    public int FilesChecked { get; set; }

    /// <summary>Gets or sets how many files failed.</summary>
    public int FilesFailed { get; set; }

    /// <summary>Gets or sets what the check found, as JSON.</summary>
    public string DetailsJson { get; set; } = "{}";

    /// <summary>Gets or sets when the check ran.</summary>
    public DateTime PerformedAt { get; set; }

    /// <summary>Gets or sets who ran the check.</summary>
    public Guid? PerformedBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
