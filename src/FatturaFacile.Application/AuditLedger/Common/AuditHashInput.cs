// <copyright file="AuditHashInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The fields of an entry that its hash covers.
/// </summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="Sequence">The position in the chain.</param>
/// <param name="EventTimestamp">The instant of the event (UTC).</param>
/// <param name="Category">The category.</param>
/// <param name="ModuleCode">The module code.</param>
/// <param name="Action">The action.</param>
/// <param name="ResourceType">The resource type.</param>
/// <param name="ResourceId">The resource id.</param>
/// <param name="ActorType">The actor type.</param>
/// <param name="ActorRef">The pseudonymous actor reference.</param>
/// <param name="ImpersonatorRef">The impersonator reference.</param>
/// <param name="ChangesJson">The JSON of the changes.</param>
/// <param name="ContextJson">The JSON of the context.</param>
/// <param name="KeyVersion">The key version.</param>
public sealed record AuditHashInput(
    Guid TenantId,
    Guid CompanyId,
    long Sequence,
    DateTime EventTimestamp,
    string? Category,
    string ModuleCode,
    string Action,
    string ResourceType,
    string ResourceId,
    string ActorType,
    string? ActorRef,
    string? ImpersonatorRef,
    string? ChangesJson,
    string? ContextJson,
    int KeyVersion)
{
    /// <summary>
    /// Builds the input of a stored row.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The input.</returns>
    public static AuditHashInput From(IAuditLedgerRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AuditHashInput(
            row.TenantId ?? Guid.Empty,
            row.CompanyId,
            row.Sequence,
            row.EventTimestamp,
            row.Category,
            row.ModuleCode,
            row.Action,
            row.ResourceType,
            row.ResourceId,
            row.ActorType,
            row.ActorRef,
            row.ImpersonatorRef,
            row.ChangesJson,
            row.ContextJson,
            row.KeyVersion);
    }

    /// <summary>
    /// Builds the input of an entry about to be chained.
    /// </summary>
    /// <param name="content">What the entry records.</param>
    /// <param name="sequence">The position in the chain.</param>
    /// <param name="keyVersion">The key version.</param>
    /// <returns>The input.</returns>
    public static AuditHashInput From(AuditEntryContent content, long sequence, int keyVersion)
    {
        ArgumentNullException.ThrowIfNull(content);
        return new AuditHashInput(
            content.TenantId,
            content.CompanyId,
            sequence,
            content.EventTimestamp,
            content.Category,
            content.ModuleCode,
            content.Action,
            content.ResourceType,
            content.ResourceId,
            content.ActorType,
            content.ActorRef,
            content.ImpersonatorRef,
            content.ChangesJson,
            content.ContextJson,
            keyVersion);
    }
}
