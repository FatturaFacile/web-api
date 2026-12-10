// <copyright file="InventoryCountBatchResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The outcome of one entry of a batch of counts.
/// </summary>
/// <param name="ClientEntryId">The id the offline client gave to the entry.</param>
/// <param name="SessionLineId">The line.</param>
/// <param name="Status">"recorded", "recount_required" or "rejected".</param>
/// <param name="RecountRound">The recount round of the line (not for a rejected entry).</param>
/// <param name="Message">Why the entry was rejected (only for a rejected entry).</param>
public sealed record InventoryCountBatchResultDto(
    Guid ClientEntryId,
    Guid SessionLineId,
    string Status,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? RecountRound,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Message);
