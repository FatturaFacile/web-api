// <copyright file="PivotRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Builds the matrix of a definition.</summary>
/// <param name="planner">The planner.</param>
/// <param name="catalog">The datasets.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class PivotRunner(ReportPlanner planner, SemanticCatalog catalog, ITenantCalendar calendar)
{
    /// <summary>Builds the matrix.</summary>
    /// <param name="document">The definition.</param>
    /// <param name="specPrefix">The prefix of the error keys of the specification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    public async Task<PivotResultDto> RunAsync(ReportDocument document, string specPrefix, CancellationToken cancellationToken)
    {
        var plan = await planner.BuildAsync(document, specPrefix, requirePivot: true, cancellationToken).ConfigureAwait(false);
        var dataset = await catalog.LocalizeAsync(plan.Dataset, locale: null, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var input = new PivotInput(plan.Source, dataset, plan.Spec, plan.Pivot!, plan.Calculated, today);
        return await PivotService.ExecuteAsync(input, cancellationToken).ConfigureAwait(false);
    }
}
