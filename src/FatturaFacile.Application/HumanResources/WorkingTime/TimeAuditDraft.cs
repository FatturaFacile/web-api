// <copyright file="TimeAuditDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>What happened to a working time record, before it is written to the history.</summary>
/// <param name="UserId">The user the record belongs to.</param>
/// <param name="EntityType">The kind of record.</param>
/// <param name="EntityId">The record.</param>
/// <param name="Action">What happened.</param>
/// <param name="Before">The values before.</param>
/// <param name="After">The values after.</param>
/// <param name="Reason">The reason.</param>
public sealed record TimeAuditDraft(
    Guid UserId,
    string EntityType,
    Guid EntityId,
    string Action,
    IReadOnlyDictionary<string, object?>? Before,
    IReadOnlyDictionary<string, object?>? After,
    string? Reason);
