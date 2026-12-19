// <copyright file="ExportJointCommissionReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportJointCommissionReportQuery"/>.</summary>
/// <param name="hours">The construction hours.</param>
public sealed class ExportJointCommissionReportQueryHandler(ConstructionHours hours) : IRequestHandler<ExportJointCommissionReportQuery, PayrollDownloadFile>
{
    private static readonly string[] Header = ["employee", "planned_hours", "worked_hours", "balance_hours", "hourly_wage", "constant_monthly_wage"];

    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(ExportJointCommissionReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollDownloadFile> HandleCoreAsync(ExportJointCommissionReportQuery request, CancellationToken cancellationToken)
    {
        var code = request.Fields.AgreementCode!;
        var year = request.Fields.AccountingYear!.Value;
        var rows = await hours.ForPaidByTheHourAsync(code, year, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> lines = [Header];
        lines.AddRange(rows.Select(r => (IReadOnlyList<string>)[r.EmployeeName ?? string.Empty, r.PlannedHours, r.WorkedHours, r.BalanceHours, r.HourlyWage, r.ConstantMonthlyWage]));
        return new PayrollDownloadFile(
            string.Create(CultureInfo.InvariantCulture, $"Joint_commission_{code}_{year}.csv"),
            "text/csv; charset=utf-8",
            CsvDocument.ToBytes(lines));
    }
}
