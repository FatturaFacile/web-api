// <copyright file="DmsOcrJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The text recognition of one version of a document.</summary>
public sealed class DmsOcrJob : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the version that was read.</summary>
    public Guid DocumentVersionId { get; set; }

    /// <summary>Gets or sets the state of the job, see <see cref="DmsOcrStatuses"/>.</summary>
    public string Status { get; set; } = DmsOcrStatuses.Queued;

    /// <summary>Gets or sets the engine that read the file.</summary>
    public string? Engine { get; set; }

    /// <summary>Gets or sets the number of pages that were read.</summary>
    public int? PageCount { get; set; }

    /// <summary>Gets or sets the confidence of the engine, from 0 to 100.</summary>
    public decimal? Confidence { get; set; }

    /// <summary>Gets or sets the recognised text.</summary>
    public string? TextContent { get; set; }

    /// <summary>Gets or sets why the job failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets how many times the job ran.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets when the engine started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the engine finished.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
