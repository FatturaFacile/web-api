// <copyright file="CrmContactMergeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>A contact merge.</summary>
/// <param name="Id">The id.</param>
/// <param name="SurvivorContactId">The contact kept.</param>
/// <param name="MergedContactId">The contact merged into it.</param>
/// <param name="Repointed">The records moved.</param>
/// <param name="Retained">The records kept.</param>
/// <param name="FilledFields">The fields copied onto the survivor.</param>
/// <param name="MergedSnapshot">The merged contact as it was.</param>
/// <param name="MergedByUserId">Who merged.</param>
/// <param name="CreatedAt">When.</param>
public sealed record CrmContactMergeDto(
    Guid Id,
    Guid SurvivorContactId,
    Guid MergedContactId,
    IReadOnlyDictionary<string, int> Repointed,
    IReadOnlyDictionary<string, int> Retained,
    IReadOnlyList<string> FilledFields,
    IReadOnlyDictionary<string, string?> MergedSnapshot,
    Guid? MergedByUserId,
    DateTime? CreatedAt)
{
    /// <summary>Gets the name of the contact that remains; filled in lists.</summary>
    public string? SurvivorName { get; init; }

    /// <summary>Builds the answer of a merge.</summary>
    /// <param name="merge">The merge.</param>
    /// <returns>The answer.</returns>
    public static CrmContactMergeDto From(CrmContactMerge merge)
    {
        ArgumentNullException.ThrowIfNull(merge);
        return new CrmContactMergeDto(
            merge.Id,
            merge.SurvivorContactId,
            merge.MergedContactId,
            JsonSerializer.Deserialize<Dictionary<string, int>>(merge.Repointed ?? "{}")!,
            JsonSerializer.Deserialize<Dictionary<string, int>>(merge.Retained ?? "{}")!,
            JsonSerializer.Deserialize<List<string>>(merge.FilledFields ?? "[]")!,
            JsonSerializer.Deserialize<Dictionary<string, string?>>(merge.MergedSnapshot ?? "{}")!,
            merge.MergedByUserId,
            merge.CreatedAt);
    }
}
