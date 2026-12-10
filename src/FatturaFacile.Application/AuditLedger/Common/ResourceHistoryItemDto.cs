// <copyright file="ResourceHistoryItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// One change of the history of a record.
/// </summary>
/// <param name="Id">The id of the entry.</param>
/// <param name="Sequence">The position in the chain.</param>
/// <param name="OccurredAt">The canonical UTC timestamp.</param>
/// <param name="Action">The action.</param>
/// <param name="Category">The category.</param>
/// <param name="DisplayActor">The readable actor.</param>
/// <param name="DisplayImpersonator">The readable impersonator.</param>
/// <param name="Channel">The channel the change came through.</param>
/// <param name="ChangedFields">The names of the fields that changed.</param>
/// <param name="Changes">The old and new values.</param>
public sealed record ResourceHistoryItemDto(
    Guid Id,
    long Sequence,
    string OccurredAt,
    string Action,
    string Category,
    string? DisplayActor,
    string? DisplayImpersonator,
    string? Channel,
    IReadOnlyList<string> ChangedFields,
    JsonNode Changes);
