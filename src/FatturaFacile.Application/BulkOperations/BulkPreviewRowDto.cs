// <copyright file="BulkPreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A checked row.</summary>
/// <param name="RowNumber">The row number.</param>
/// <param name="Status">"valid", "warning", "error" or "duplicate".</param>
/// <param name="Raw">The cells by header.</param>
/// <param name="Normalized">The normalized texts by field.</param>
/// <param name="Issues">The issues.</param>
/// <param name="DuplicateOf">The existing record the row matches.</param>
public sealed record BulkPreviewRowDto(
    int RowNumber,
    string Status,
    IReadOnlyDictionary<string, string?> Raw,
    IReadOnlyDictionary<string, string?> Normalized,
    IReadOnlyList<BulkPreviewIssueDto> Issues,
    Guid? DuplicateOf);
