// <copyright file="GetJointCommissionReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetJointCommissionReportQuery"/>.</summary>
/// <param name="hours">The construction hours.</param>
public sealed class GetJointCommissionReportQueryHandler(ConstructionHours hours) : IRequestHandler<GetJointCommissionReportQuery, JointCommissionReportDto>
{
    /// <inheritdoc/>
    public Task<JointCommissionReportDto> Handle(GetJointCommissionReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Number(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

    private async Task<JointCommissionReportDto> HandleCoreAsync(GetJointCommissionReportQuery request, CancellationToken cancellationToken)
    {
        var code = request.Fields.AgreementCode!;
        var year = request.Fields.AccountingYear!.Value;
        var rows = await hours.ForPaidByTheHourAsync(code, year, cancellationToken).ConfigureAwait(false);
        var (_, startMonth) = await hours.ParametersAsync(code, year, cancellationToken).ConfigureAwait(false);
        var start = new DateOnly(year, startMonth, 1);
        var planned = rows.Sum(r => Number(r.PlannedHours));
        var worked = rows.Sum(r => Number(r.WorkedHours));
        return new JointCommissionReportDto
        {
            AgreementCode = code,
            AccountingYear = year,
            PeriodStart = start,
            PeriodEnd = start.AddYears(1).AddDays(-1),
            TotalPlannedHours = FrontierDecimals.Money(planned),
            TotalWorkedHours = FrontierDecimals.Money(worked),
            TotalBalanceHours = FrontierDecimals.Money(worked - planned),
            Employees = rows,
        };
    }
}
