// <copyright file="BiPivotResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A pivot table.</summary>
/// <param name="RowDimensions">The dimensions down the left.</param>
/// <param name="ColumnDimensions">The dimensions across the top.</param>
/// <param name="Values">The figures of every cell.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The rows.</param>
/// <param name="ColumnTotals">The totals by column index.</param>
/// <param name="GrandTotals">The totals of the whole table.</param>
public sealed record BiPivotResultDto(
    IReadOnlyList<BiPivotDimensionDto> RowDimensions,
    IReadOnlyList<BiPivotDimensionDto> ColumnDimensions,
    IReadOnlyList<BiPivotValueDto> Values,
    IReadOnlyList<BiPivotColumnDto> Columns,
    IReadOnlyList<BiPivotRowDto> Rows,
    IReadOnlyDictionary<string, IReadOnlyDictionary<string, object?>> ColumnTotals,
    IReadOnlyDictionary<string, object?> GrandTotals);
