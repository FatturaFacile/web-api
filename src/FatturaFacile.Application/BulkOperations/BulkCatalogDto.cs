// <copyright file="BulkCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>What the bulk engine supports.</summary>
/// <param name="Entities">The entities.</param>
/// <param name="DedupeStrategies">The duplicate strategies.</param>
/// <param name="UpdateModes">The update modes.</param>
/// <param name="Delimiters">The delimiters.</param>
/// <param name="Encodings">The encodings.</param>
/// <param name="Normalizers">The normalizers.</param>
/// <param name="BulkUpdateModes">The change modes of bulk updates.</param>
public sealed record BulkCatalogDto(
    IReadOnlyList<BulkEntityDto> Entities,
    IReadOnlyList<string> DedupeStrategies,
    IReadOnlyList<string> UpdateModes,
    IReadOnlyList<string> Delimiters,
    IReadOnlyList<string> Encodings,
    IReadOnlyList<BulkNormalizerDto> Normalizers,
    IReadOnlyList<string> BulkUpdateModes);
