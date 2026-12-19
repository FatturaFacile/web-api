// <copyright file="ExpenseAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An entry to add to the history of an expense report.</summary>
/// <param name="Action">The action.</param>
/// <param name="ActorId">Who did it.</param>
/// <param name="FromStatus">The status before the action.</param>
/// <param name="ToStatus">The status after the action.</param>
/// <param name="Payload">The details.</param>
/// <param name="LineId">The line the entry is about.</param>
public sealed record ExpenseAuditEntry(
    string Action,
    Guid? ActorId,
    string? FromStatus = null,
    string? ToStatus = null,
    IReadOnlyDictionary<string, object?>? Payload = null,
    Guid? LineId = null);
