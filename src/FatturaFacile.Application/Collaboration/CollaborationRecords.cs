// <copyright file="CollaborationRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The registered record types, seen by the current member: only types whose module they may read are open.</summary>
/// <param name="sources">The registered types.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class CollaborationRecords(
    IEnumerable<ICollaborationRecordSource> sources,
    IModuleAccessGate gate,
    ICurrentUserService currentUser,
    ITenantProvider tenant)
{
    /// <summary>Gets the keys of every registered type.</summary>
    public IReadOnlyList<string> Keys { get; } = [.. sources.Select(s => s.Key)];

    /// <summary>Gets the active company.</summary>
    /// <returns>The company.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">There is no active company.</exception>
    public Guid TenantId() => tenant.TenantId ?? throw CollaborationErrors.RecordForbidden();

    /// <summary>Lists the types the member may read, in registration order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The types.</returns>
    public async Task<IReadOnlyList<ICollaborationRecordSource>> ReadableAsync(CancellationToken cancellationToken)
    {
        List<ICollaborationRecordSource> readable = [];
        foreach (var source in sources)
        {
            if (await MayReadAsync(source, cancellationToken).ConfigureAwait(false))
            {
                readable.Add(source);
            }
        }

        return readable;
    }

    /// <summary>Gets a record of the company that the member may read.</summary>
    /// <param name="type">The type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The type and the record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The type or the record is unknown.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The module of the type is not readable.</exception>
    public async Task<(ICollaborationRecordSource Source, CollaborationRecord Record)> RequireAsync(string type, Guid recordId, CancellationToken cancellationToken)
    {
        var source = sources.FirstOrDefault(s => string.Equals(s.Key, type, StringComparison.Ordinal)) ?? throw CollaborationErrors.UnknownType();
        if (!await MayReadAsync(source, cancellationToken).ConfigureAwait(false))
        {
            throw CollaborationErrors.RecordForbidden();
        }

        var record = await source.FindAsync(recordId, TenantId(), cancellationToken).ConfigureAwait(false);
        return (source, record ?? throw CollaborationErrors.RecordNotFound());
    }

    private Task<bool> MayReadAsync(ICollaborationRecordSource source, CancellationToken cancellationToken) =>
        gate.AllowsAsync(currentUser.UserId, tenant.TenantId, source.Module, ModuleAccessLevel.Read, cancellationToken);
}
