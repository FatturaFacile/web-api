// <copyright file="AuditEntryContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// What an entry of the audit ledger records, before it is chained.
/// </summary>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="EventTimestamp">The instant of the event (UTC).</param>
/// <param name="ModuleCode">The module code.</param>
/// <param name="Action">The action.</param>
/// <param name="ResourceType">The resource type.</param>
/// <param name="ResourceId">The resource id.</param>
/// <param name="ActorUserId">The acting user.</param>
/// <param name="ActorType">The actor type.</param>
/// <param name="ActorRef">The pseudonymous reference of the actor.</param>
/// <param name="ImpersonatorRef">The reference of the impersonating user.</param>
/// <param name="Channel">The channel.</param>
/// <param name="RequestId">The request id.</param>
/// <param name="Category">The category.</param>
/// <param name="ChangesJson">The canonical JSON of the changes.</param>
/// <param name="ContextJson">The JSON of the context.</param>
/// <param name="IpAddress">The truncated client address.</param>
/// <param name="UserAgent">The user agent.</param>
public sealed record AuditEntryContent(
    Guid TenantId,
    Guid CompanyId,
    DateTime EventTimestamp,
    string ModuleCode,
    string Action,
    string ResourceType,
    string ResourceId,
    Guid? ActorUserId,
    string ActorType,
    string? ActorRef,
    string? ImpersonatorRef,
    string? Channel,
    string? RequestId,
    string? Category,
    string? ChangesJson,
    string? ContextJson,
    string? IpAddress,
    string? UserAgent);
