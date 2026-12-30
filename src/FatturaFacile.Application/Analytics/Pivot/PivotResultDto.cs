// <copyright file="PivotResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A pivot matrix.</summary>
/// <param name="RowDimensions">The row groupings.</param>
/// <param name="ColumnDimensions">The column groupings.</param>
/// <param name="Values">The values of the cells.</param>
/// <param name="ColumnHeaders">The columns.</param>
/// <param name="HasTotalColumn">Whether there is a total column.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Chart">The chart.</param>
/// <param name="Meta">The description.</param>
public sealed record PivotResultDto(
    IReadOnlyList<PivotDimensionColumnDto> RowDimensions,
    IReadOnlyList<PivotDimensionColumnDto> ColumnDimensions,
    IReadOnlyList<PivotValueColumnDto> Values,
    IReadOnlyList<PivotColumnHeaderDto> ColumnHeaders,
    bool HasTotalColumn,
    IReadOnlyList<PivotRowDto> Rows,
    PivotChartDto? Chart,
    PivotMetaDto Meta);
