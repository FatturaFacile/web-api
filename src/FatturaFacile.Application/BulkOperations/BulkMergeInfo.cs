// <copyright file="BulkMergeInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>What a merge did.</summary>
/// <param name="SurvivorId">The record that stayed.</param>
/// <param name="DuplicateIds">The records merged into it.</param>
/// <param name="FieldChoices">The record whose value won, by field.</param>
/// <param name="Repointed">The number of references moved to the survivor.</param>
public sealed record BulkMergeInfo(Guid SurvivorId, IReadOnlyList<Guid> DuplicateIds, IReadOnlyDictionary<string, string>? FieldChoices, int Repointed);
