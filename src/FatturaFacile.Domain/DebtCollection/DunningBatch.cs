// <copyright file="DunningBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A bulk dispatch of notices with its progress, the Laravel table "dc_batches".</summary>
public sealed class DunningBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel, one of <see cref="DunningChannels"/>.</summary>
    public string Channel { get; set; } = DunningChannels.Email;

    /// <summary>Gets or sets the status, one of <see cref="DunningBatchStatuses"/>.</summary>
    public string Status { get; set; } = DunningBatchStatuses.Pending;

    /// <summary>Gets or sets the number of notices.</summary>
    public int Total { get; set; }

    /// <summary>Gets or sets the number of notices sent.</summary>
    public int Sent { get; set; }

    /// <summary>Gets or sets the number of notices that failed.</summary>
    public int Failed { get; set; }

    /// <summary>Gets or sets when the dispatch started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when every notice had been tried.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
