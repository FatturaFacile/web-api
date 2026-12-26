// <copyright file="BulkMergePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>What a merge would do.</summary>
/// <param name="SurvivorId">The record that stays.</param>
/// <param name="DuplicateIds">The records that would be removed.</param>
/// <param name="Changes">The values of the survivor that would change.</param>
/// <param name="References">The number of references that would move.</param>
public sealed record BulkMergePreviewDto(Guid SurvivorId, IReadOnlyList<Guid> DuplicateIds, IReadOnlyList<BulkMergeFieldDto> Changes, int References);
