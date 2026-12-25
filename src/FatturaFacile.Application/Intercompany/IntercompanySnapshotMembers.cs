// <copyright file="IntercompanySnapshotMembers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the entities of the snapshot of a run and their effective ownership.
/// </summary>
public static class IntercompanySnapshotMembers
{
    private const decimal Full = 100m;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    /// <summary>Reads the entities.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The entities, in the order of the snapshot.</returns>
    public static IReadOnlyList<IntercompanySnapshotMember> Read(ConsolidationRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return JsonSerializer.Deserialize<List<IntercompanySnapshotMember>>(run.MembersSnapshotJson, Options) ?? [];
    }

    /// <summary>The share held through the chain of holders.</summary>
    /// <param name="members">The entities.</param>
    /// <param name="member">The entity.</param>
    /// <returns>The effective percentage.</returns>
    public static decimal Effective(IReadOnlyList<IntercompanySnapshotMember> members, IntercompanySnapshotMember member)
    {
        ArgumentNullException.ThrowIfNull(members);
        ArgumentNullException.ThrowIfNull(member);
        var share = member.OwnershipPercentage;
        var seen = new HashSet<Guid> { member.TenantId };
        var current = member;
        while (current.HolderTenantId is { } holderId && seen.Add(holderId) && members.FirstOrDefault(m => m.TenantId == holderId) is { IsParent: false } holder)
        {
            share = share * holder.OwnershipPercentage / Full;
            current = holder;
        }

        return ConsolidationNumbers.Amount(share);
    }
}
