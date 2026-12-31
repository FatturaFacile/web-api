// <copyright file="PivotService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>Builds pivot matrices; every level of totals is aggregated on its own, so averages and distinct counts are right.</summary>
public static class PivotService
{
    /// <summary>The most cells of a matrix.</summary>
    public const int MaxCells = 100_000;

    private const int MaxChartCategories = 200;

    /// <summary>Builds a matrix.</summary>
    /// <param name="input">The source, the dataset (with its labels), the specification whose groupings are rows then columns, the pivot and the calculated values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    public static Task<PivotResultDto> ExecuteAsync(PivotInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ExecuteCoreAsync(input, cancellationToken);
    }

    private static async Task<PivotResultDto> ExecuteCoreAsync(PivotInput input, CancellationToken cancellationToken)
    {
        var (current, _) = ReportEngine.Periods(input.Spec, input.Today);
        var rows = await ReportEngine.RowsAsync(input.Source, input.Dataset, input.Spec, current, cancellationToken).ConfigureAwait(false);
        return new PivotMatrix(input, rows).Build(MaxCells, MaxChartCategories);
    }
}
