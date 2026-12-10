// <copyright file="AuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// An entry of the audit ledger as the API presents it.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="Sequence">The position in the chain of the tenant.</param>
/// <param name="OccurredAt">The canonical UTC timestamp of the event.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="Category">The category.</param>
/// <param name="Module">The module code.</param>
/// <param name="Action">The action.</param>
/// <param name="ResourceType">The resource type.</param>
/// <param name="ResourceId">The resource id.</param>
/// <param name="ActorType">The actor type.</param>
/// <param name="ActorRef">The pseudonymous actor reference.</param>
/// <param name="DisplayActor">The readable actor: the user name, or the erased label once the user was erased.</param>
/// <param name="ImpersonatorRef">The impersonator reference.</param>
/// <param name="DisplayImpersonator">The readable impersonator.</param>
/// <param name="Changes">The old and new values.</param>
/// <param name="Context">The request context (channel, request id, address, user agent).</param>
/// <param name="PreviousHash">The hash of the previous entry.</param>
/// <param name="Hash">The hash of the entry.</param>
/// <param name="KeyVersion">The key version.</param>
/// <param name="HashVersion">The hash version.</param>
public sealed record AuditEntryDto(
    Guid Id,
    long Sequence,
    string OccurredAt,
    Guid TenantId,
    Guid CompanyId,
    string Category,
    string Module,
    string Action,
    string ResourceType,
    string ResourceId,
    string ActorType,
    string? ActorRef,
    string? DisplayActor,
    string? ImpersonatorRef,
    string? DisplayImpersonator,
    JsonNode Changes,
    JsonNode Context,
    string PreviousHash,
    string Hash,
    int? KeyVersion,
    int HashVersion);
