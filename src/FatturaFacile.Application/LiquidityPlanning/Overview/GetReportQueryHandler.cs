// <copyright file="GetReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Handles <see cref="GetReportQuery"/>.</summary>
/// <param name="resolver">The scenario resolver.</param>
/// <param name="reports">The report builder.</param>
public sealed class GetReportQueryHandler(OverviewResolver resolver, ReportService reports) : IRequestHandler<GetReportQuery, ReportDto>
{
    /// <inheritdoc/>
    public Task<ReportDto> Handle(GetReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReportDto> HandleCoreAsync(GetReportQuery request, CancellationToken cancellationToken)
    {
        var (levers, info) = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        return await reports.BuildAsync(levers, request.AsOf.Value, info, cancellationToken).ConfigureAwait(false);
    }
}
