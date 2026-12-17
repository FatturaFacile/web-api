// <copyright file="ForecastPayrollQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="ForecastPayrollQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="clock">The clock.</param>
public sealed class ForecastPayrollQueryHandler(IRepository<Employee> employees, IDateTimeProvider clock) : IRequestHandler<ForecastPayrollQuery, PayrollForecastDto>
{
    /// <inheritdoc/>
    public Task<PayrollForecastDto> Handle(ForecastPayrollQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollForecastDto> HandleCoreAsync(ForecastPayrollQuery request, CancellationToken cancellationToken)
    {
        var statuses = EmploymentStatuses.Working;
        var working = await employees.ListAsync(x => statuses.Contains(x.EmploymentStatus), cancellationToken).ConfigureAwait(false);
        var monthly = working.Sum(x => x.BaseAnnualSalary) / 12m;
        return new PayrollForecastDto(
            request.PeriodCode ?? clock.UtcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            working.Count,
            Math.Round(monthly * 1.35m, 2, MidpointRounding.AwayFromZero),
            Math.Round(monthly * 0.15m, 2, MidpointRounding.AwayFromZero));
    }
}
