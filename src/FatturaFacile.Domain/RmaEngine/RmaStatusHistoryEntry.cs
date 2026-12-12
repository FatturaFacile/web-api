// <copyright file="RmaStatusHistoryEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// One status change of an RMA authorisation (Laravel "RmaStatusHistoryEntry", table "rma_engine_status_history"): who moved it, from which
/// status to which, and the context of the move.
/// </summary>
/// <param name="rmaId">The return.</param>
/// <param name="fromStatus">The previous status; none for the opening of the return.</param>
/// <param name="toStatus">The new status.</param>
/// <param name="actorId">The user who moved the return.</param>
/// <param name="note">The note of the move.</param>
/// <param name="metadata">The context of the move, as JSON.</param>
public sealed class RmaStatusHistoryEntry(Guid rmaId, string? fromStatus, string toStatus, Guid? actorId, string? note, string? metadata) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of a note.</summary>
    public const int NoteMaxLength = 2000;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid RmaId { get; } = rmaId;

    /// <summary>Gets the previous status.</summary>
    public string? FromStatus { get; } = fromStatus;

    /// <summary>Gets the new status.</summary>
    public string ToStatus { get; } = CatalogText.Required(toStatus, 20, nameof(toStatus));

    /// <summary>Gets the user who moved the return.</summary>
    public Guid? ActorId { get; } = actorId;

    /// <summary>Gets the note of the move.</summary>
    public string? Note { get; } = CatalogText.Optional(note, NoteMaxLength, nameof(note));

    /// <summary>Gets the context of the move, as JSON.</summary>
    public string? Metadata { get; } = metadata;

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
