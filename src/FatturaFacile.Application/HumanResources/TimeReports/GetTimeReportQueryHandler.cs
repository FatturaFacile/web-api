// <copyright file="GetTimeReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Handles <see cref="GetTimeReportQuery"/>: everyone reads the own report, the owners and administrators that of any user.</summary>
/// <param name="actors">The actors.</param>
/// <param name="calculator">The calculator.</param>
/// <param name="locations">The work location summary.</param>
public sealed class GetTimeReportQueryHandler(TimeActors actors, TimeReportCalculator calculator, WorkLocationSummary locations)
    : IRequestHandler<GetTimeReportQuery, TimeReportDto>
{
    /// <inheritdoc/>
    public Task<TimeReportDto> Handle(GetTimeReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeReportDto> HandleCoreAsync(GetTimeReportQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var from = request.From!.Value;
        var to = request.To!.Value;
        var report = await calculator.EvaluateAsync(employeeId, from, to, cancellationToken).ConfigureAwait(false);
        var days = await locations.DaysByLocationAsync(employeeId, from, to, cancellationToken).ConfigureAwait(false);
        return TimeReportViews.View(report, days);
    }
}
