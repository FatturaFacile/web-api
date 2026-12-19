// <copyright file="ExportYearEndReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportYearEndReportQuery"/>.</summary>
/// <param name="filings">The collector of the closed payslips.</param>
public sealed class ExportYearEndReportQueryHandler(PayrollFilings filings) : IRequestHandler<ExportYearEndReportQuery, PayrollDownloadFile>
{
    private static readonly string[] Header = ["employee", "ahv_number", "work_canton", "payslips", "gross_chf", "withholding_tax_basis_chf", "withholding_tax_chf", "social_contributions_chf"];

    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(ExportYearEndReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string[] Row(PayrollFilingEmployeeDto filing) =>
    [
        filing.EmployeeName,
        filing.AhvNumber ?? string.Empty,
        filing.WorkCanton ?? string.Empty,
        filing.Payslips.ToString(CultureInfo.InvariantCulture),
        filing.GrossSalary,
        filing.WithholdingTaxBasis,
        filing.WithholdingTax,
        filing.SocialContributions,
    ];

    private async Task<PayrollDownloadFile> HandleCoreAsync(ExportYearEndReportQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var rows = await filings.CollectAsync(year, 1, 12, canton: null, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> lines = [Header];
        lines.AddRange(rows.Select(Row));
        return new PayrollDownloadFile(string.Create(CultureInfo.InvariantCulture, $"Year_end_{year}.csv"), "text/csv; charset=utf-8", CsvDocument.ToBytes(lines));
    }
}
