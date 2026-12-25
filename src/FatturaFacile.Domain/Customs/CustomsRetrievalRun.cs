// <copyright file="CustomsRetrievalRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A download of assessment decisions of a period ("customs_retrieval_runs").</summary>
public sealed class CustomsRetrievalRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Gateway { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly DateFrom { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly DateTo { get; set; }

    /// <summary>Gets or sets the status, see <see cref="CustomsRetrievalStatuses"/>.</summary>
    public string Status { get; set; } = CustomsRetrievalStatuses.Running;

    /// <summary>Gets or sets the decisions the channel listed.</summary>
    public int ListedCount { get; set; }

    /// <summary>Gets or sets the decisions archived.</summary>
    public int StoredCount { get; set; }

    /// <summary>Gets or sets the decisions already archived.</summary>
    public int DuplicateCount { get; set; }

    /// <summary>Gets or sets the decisions that failed.</summary>
    public int FailedCount { get; set; }

    /// <summary>Gets or sets the errors as a JSON array.</summary>
    public string? Errors { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime StartedAt { get; set; }

    /// <summary>Gets or sets when the run ended.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
