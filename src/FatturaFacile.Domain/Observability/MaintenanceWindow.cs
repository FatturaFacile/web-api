// <copyright file="MaintenanceWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>Scheduled maintenance announced on the public status page (table "observability_maintenance_windows"). Platform record: not filtered by tenant.</summary>
public sealed class MaintenanceWindow : IEntity, ISoftDeletable
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company; windows of the platform have none and only those are public.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the message.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the affected components as JSON; none means the whole platform.</summary>
    public string ComponentsJson { get; set; } = "[]";

    /// <summary>Gets or sets the start (UTC).</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Gets or sets the end (UTC).</summary>
    public DateTime EndsAt { get; set; }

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
