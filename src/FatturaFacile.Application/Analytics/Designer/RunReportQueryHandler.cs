// <copyright file="RunReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Calculates a report that is not saved.</summary>
/// <param name="planner">The planner.</param>
/// <param name="engine">The report engine.</param>
public sealed class RunReportQueryHandler(ReportPlanner planner, ReportEngine engine) : IRequestHandler<RunReportQuery, ReportResultDto>
{
    /// <inheritdoc/>
    public Task<ReportResultDto> Handle(RunReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReportResultDto> HandleCoreAsync(RunReportQuery request, CancellationToken cancellationToken)
    {
        var plan = await planner.BuildAsync(request.Document, "spec.", requirePivot: false, cancellationToken).ConfigureAwait(false);
        var table = await engine.TableAsync(plan.Dataset.Key, plan.Spec, locale: null, cancellationToken).ConfigureAwait(false);
        return ReportPaging.Cut(table, request.Page, request.PerPage);
    }
}
