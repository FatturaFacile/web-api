// <copyright file="RmaHistoryEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// One status change of an RMA authorisation.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="FromStatus">The previous status.</param>
/// <param name="ToStatus">The new status.</param>
/// <param name="ActorId">The user who moved the return.</param>
/// <param name="Note">The note of the move.</param>
/// <param name="Metadata">The context of the move.</param>
/// <param name="CreatedAt">When the move happened.</param>
public sealed record RmaHistoryEntryDto(Guid Id, string? FromStatus, string ToStatus, Guid? ActorId, string? Note, JsonElement? Metadata, DateTime? CreatedAt)
{
    /// <summary>
    /// Builds the view of an entry.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The view.</returns>
    public static RmaHistoryEntryDto From(RmaStatusHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new RmaHistoryEntryDto(
            entry.Id,
            entry.FromStatus,
            entry.ToStatus,
            entry.ActorId,
            entry.Note,
            entry.Metadata is null ? null : JsonSerializer.Deserialize<JsonElement>(entry.Metadata),
            entry.CreatedAt);
    }
}
