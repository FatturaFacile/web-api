// <copyright file="RunDesignedReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Calculates a saved report with the permissions of the caller.</summary>
/// <param name="access">The access rules.</param>
/// <param name="planner">The planner.</param>
/// <param name="engine">The report engine.</param>
public sealed class RunDesignedReportQueryHandler(DesignedReportAccess access, ReportPlanner planner, ReportEngine engine)
    : IRequestHandler<RunDesignedReportQuery, ReportResultDto>
{
    /// <inheritdoc/>
    public Task<ReportResultDto> Handle(RunDesignedReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReportResultDto> HandleCoreAsync(RunDesignedReportQuery request, CancellationToken cancellationToken)
    {
        var report = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var plan = await planner.BuildAsync(StoredReport.Document(report), string.Empty, requirePivot: false, cancellationToken).ConfigureAwait(false);
        var table = await engine.TableAsync(plan.Dataset.Key, plan.Spec, locale: null, cancellationToken).ConfigureAwait(false);
        return ReportPaging.Cut(table, request.Page, request.PerPage);
    }
}
