// <copyright file="SpreadsheetImportPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>What a spreadsheet holds and how its columns would be mapped.</summary>
/// <param name="Headers">The column headers.</param>
/// <param name="Sample">The first rows.</param>
/// <param name="RowCount">The data rows.</param>
/// <param name="SuggestedMapping">The target field to header suggestions.</param>
/// <param name="Fields">The target fields.</param>
public sealed record SpreadsheetImportPreviewDto(
    IReadOnlyList<string> Headers,
    IReadOnlyList<IReadOnlyDictionary<string, string>> Sample,
    int RowCount,
    IReadOnlyDictionary<string, string> SuggestedMapping,
    IReadOnlyList<string> Fields);
