// <copyright file="Runbook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>What to do when an alert fires (table "observability_runbooks"). Platform record: not filtered by tenant.</summary>
public sealed class Runbook : IEntity, ISoftDeletable
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company, if the runbook is about one.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the summary.</summary>
    public string? Summary { get; set; }

    /// <summary>Gets or sets the steps as JSON.</summary>
    public string StepsJson { get; set; } = "[]";

    /// <summary>Gets or sets the diagnostic commands as JSON.</summary>
    public string? DiagnosticsJson { get; set; }

    /// <summary>Gets or sets the escalation levels as JSON.</summary>
    public string? EscalationJson { get; set; }

    /// <summary>Gets or sets the on-call data as JSON.</summary>
    public string? OncallJson { get; set; }

    /// <summary>Gets or sets the creation instant (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the last change (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    /// <inheritdoc/>
    public DateTime? DeletedAt { get; set; }

    /// <inheritdoc/>
    public Guid? DeletedBy { get; set; }

    /// <inheritdoc/>
    public bool IsDeleted => DeletedAt is not null;

    /// <inheritdoc/>
    public void MarkDeleted(DateTime at, Guid? by)
    {
        DeletedAt = at;
        DeletedBy = by;
    }

    /// <inheritdoc/>
    public void Restore()
    {
        DeletedAt = null;
        DeletedBy = null;
    }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
