// <copyright file="ExportWithholdingStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportWithholdingStatementQuery"/>.</summary>
/// <param name="filings">The payroll filings.</param>
public sealed class ExportWithholdingStatementQueryHandler(PayrollFilings filings) : IRequestHandler<ExportWithholdingStatementQuery, PayrollDownloadFile>
{
    private static readonly string[] Header = ["employee", "ahv_number", "work_canton", "payslips", "gross_chf", "withholding_tax_basis_chf", "withholding_tax_chf"];

    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(ExportWithholdingStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string[] Row(PayrollFilingEmployeeDto r) =>
    [
        r.EmployeeName,
        r.AhvNumber ?? string.Empty,
        r.WorkCanton ?? string.Empty,
        r.Payslips.ToString(CultureInfo.InvariantCulture),
        r.GrossSalary,
        r.WithholdingTaxBasis,
        r.WithholdingTax,
    ];

    private async Task<PayrollDownloadFile> HandleCoreAsync(ExportWithholdingStatementQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var type = request.PeriodType!;
        var period = request.Period!.Value;
        var canton = request.Canton!;
        var (first, last) = PayrollWithholdingPeriodTypes.Months(type, period);
        var rows = await filings.CollectAsync(year, first, last, canton, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> lines = [Header];
        lines.AddRange(rows.Select(Row));
        return new PayrollDownloadFile(
            string.Create(CultureInfo.InvariantCulture, $"Withholding_statement_{canton}_{year}_{type}_{period}.csv"),
            "text/csv; charset=utf-8",
            CsvDocument.ToBytes(lines));
    }
}
