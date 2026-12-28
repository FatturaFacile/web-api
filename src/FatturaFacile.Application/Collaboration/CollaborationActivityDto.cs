// <copyright file="CollaborationActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>An entry of the audit ledger of a record. Values are not exposed, only which fields changed.</summary>
/// <param name="Id">The entry.</param>
/// <param name="Action">The action.</param>
/// <param name="ModuleCode">The module that acted.</param>
/// <param name="Actor">The user who acted, or null for the system.</param>
/// <param name="ChangedFields">The names of the changed fields.</param>
/// <param name="OccurredAt">When it happened.</param>
public sealed record CollaborationActivityDto(
    Guid Id,
    string Action,
    string ModuleCode,
    CollaborationPersonDto? Actor,
    IReadOnlyList<string> ChangedFields,
    DateTime OccurredAt);
