// <copyright file="GetPayrollTimeViewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Handles <see cref="GetPayrollTimeViewQuery"/>. The view is computed on demand and stored nowhere: the recorded minutes
/// are returned untouched next to the minutes the payroll reads. The tolerance, rounding and allowance rules of the
/// schedule groups and the night work compensation are not modelled yet, so the payroll minutes equal the recorded ones.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="calculator">The calculator.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class GetPayrollTimeViewQueryHandler(TimeActors actors, TimeReportCalculator calculator, IRepository<TimeProfile> profiles)
    : IRequestHandler<GetPayrollTimeViewQuery, PayrollTimeViewDto>
{
    /// <inheritdoc/>
    public Task<PayrollTimeViewDto> Handle(GetPayrollTimeViewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollTimeViewDto> HandleCoreAsync(GetPayrollTimeViewQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var from = request.From!.Value;
        var to = request.To!.Value;
        var report = await calculator.EvaluateAsync(employeeId, from, to, cancellationToken).ConfigureAwait(false);
        var profile = (await profiles.ListAsync(x => x.UserId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var days = report.Days
            .Select(x => new PayrollTimeDayDto
            {
                Date = x.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                RecordedMinutes = x.WorkedMinutes,
                PayrollMinutes = x.WorkedMinutes,
                NightMinutes = x.NightMinutes,
            })
            .ToList();
        return new PayrollTimeViewDto
        {
            EmployeeId = employeeId,
            From = from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            To = to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Days = days,
            Totals = new PayrollTimeTotalsDto
            {
                RecordedMinutes = days.Sum(x => x.RecordedMinutes),
                PayrollMinutes = days.Sum(x => x.PayrollMinutes),
                NightMinutes = days.Sum(x => x.NightMinutes),
                IsRegularNightWorker = profile?.IsRegularNightWorker ?? false,
            },
        };
    }
}
