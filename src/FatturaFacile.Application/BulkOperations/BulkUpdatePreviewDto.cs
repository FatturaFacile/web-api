// <copyright file="BulkUpdatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>What a bulk update would do.</summary>
/// <param name="AffectedCount">The number of selected records.</param>
/// <param name="Sample">The first records.</param>
public sealed record BulkUpdatePreviewDto(int AffectedCount, IReadOnlyList<BulkUpdatePreviewRowDto> Sample);
