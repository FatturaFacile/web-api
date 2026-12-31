// <copyright file="BulkPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The preview of an import.</summary>
/// <param name="Columns">The columns with their mapped fields.</param>
/// <param name="Rows">The checked rows.</param>
/// <param name="Summary">The counters of the checked rows.</param>
/// <param name="DryRun">The last full dry-run.</param>
/// <param name="Operation">The operation.</param>
public sealed record BulkPreviewDto(
    IReadOnlyList<BulkColumnDto> Columns,
    IReadOnlyList<BulkPreviewRowDto> Rows,
    BulkPreviewSummaryDto Summary,
    BulkDryRunSummary? DryRun,
    BulkOperationDto Operation);
