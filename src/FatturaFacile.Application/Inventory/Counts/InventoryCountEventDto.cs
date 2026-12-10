// <copyright file="InventoryCountEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// One entry of the audit trail of a count: freeze and unfreeze, assignment, recounts, submission, approvals and rejections.
/// </summary>
/// <param name="Id">The event.</param>
/// <param name="InventoryCountLineId">The line the event is about, if any.</param>
/// <param name="Event">The event name.</param>
/// <param name="UserId">The user behind the event.</param>
/// <param name="Payload">The details of the event, if any.</param>
/// <param name="CreatedAt">When it happened.</param>
public sealed record InventoryCountEventDto(Guid Id, Guid? InventoryCountLineId, string Event, Guid? UserId, JsonElement? Payload, DateTime? CreatedAt)
{
    /// <summary>
    /// Maps an event.
    /// </summary>
    /// <param name="entry">The event.</param>
    /// <returns>The DTO.</returns>
    public static InventoryCountEventDto From(InventoryCountEvent entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        JsonElement? payload = string.IsNullOrEmpty(entry.Payload) ? null : JsonSerializer.Deserialize<JsonElement>(entry.Payload);
        return new InventoryCountEventDto(entry.Id, entry.InventoryCountLineId, entry.Event, entry.UserId, payload, entry.CreatedAt);
    }
}
