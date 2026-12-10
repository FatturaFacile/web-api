// <copyright file="AppendAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// A request to append an entry to the audit ledger of the current tenant.
/// </summary>
/// <param name="ModuleCode">The module that acted ("AUDIT", "INVOICING", ...).</param>
/// <param name="Action">The action ("CREATED", "AUDIT_EXPORT_DOWNLOADED", ...); stored upper-case, at most 50 characters.</param>
/// <param name="ResourceType">The type of the record the action is about.</param>
/// <param name="ResourceId">The id of the record.</param>
/// <param name="Before">The values before the action.</param>
/// <param name="After">The values after the action.</param>
/// <param name="Category">The category; inferred from the action when omitted.</param>
/// <param name="ActorType">The actor type; "user" when a user acts, otherwise "system".</param>
public sealed record AppendAuditEntry(
    string ModuleCode,
    string Action,
    string ResourceType,
    string ResourceId,
    IReadOnlyDictionary<string, object?>? Before = null,
    IReadOnlyDictionary<string, object?>? After = null,
    string? Category = null,
    string? ActorType = null);
