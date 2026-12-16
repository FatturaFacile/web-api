// <copyright file="DunningExclusion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A manual, dispute or legal-hold exclusion of a customer, or of one open item, from dunning; the Laravel table "dc_exclusions".</summary>
public sealed class DunningExclusion : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the open item; <see langword="null"/> excludes every item of the customer.</summary>
    public Guid? ReceivableItemId { get; set; }

    /// <summary>Gets or sets the type, one of <see cref="DebtCollectionLookups.ExclusionTypes"/>.</summary>
    public string Type { get; set; } = "manual";

    /// <summary>Gets or sets the reason.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets when the exclusion was lifted.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Gets or sets the user who lifted the exclusion.</summary>
    public Guid? ReleasedBy { get; set; }

    /// <summary>Gets or sets the note written when the exclusion was lifted.</summary>
    public string? ReleaseNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
