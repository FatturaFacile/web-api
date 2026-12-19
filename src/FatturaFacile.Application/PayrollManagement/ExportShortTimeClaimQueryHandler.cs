// <copyright file="ExportShortTimeClaimQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportShortTimeClaimQuery"/>.</summary>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
public sealed class ExportShortTimeClaimQueryHandler(ShortTimeClaims claims) : IRequestHandler<ExportShortTimeClaimQuery, PayrollDownloadFile>
{
    private static readonly string[] Header =
    [
        "employee", "consented", "target_hours", "worked_hours", "absence_hours", "overtime_hours", "regular_allowances", "insured_salary", "lost_hours", "hourly_wage", "compensation",
    ];

    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(ExportShortTimeClaimQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string[] Row(PayrollShortTimeClaimLineDto line) =>
    [
        line.EmployeeName,
        line.Consented ? "1" : "0",
        line.TargetHours,
        line.WorkedHours,
        line.AbsenceHours,
        line.OvertimeHours,
        line.RegularAllowances,
        line.InsuredSalary,
        line.LostHours,
        line.HourlyWage,
        line.Compensation,
    ];

    private async Task<PayrollDownloadFile> HandleCoreAsync(ExportShortTimeClaimQuery request, CancellationToken cancellationToken)
    {
        var claim = await claims.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await claims.LinesOfAsync(claim.Id, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> rows = [Header];
        rows.AddRange(lines.Select(Row));
        var name = string.Create(CultureInfo.InvariantCulture, $"Short_time_claim_{claim.Year:0000}-{claim.Month:00}.csv");
        return new PayrollDownloadFile(name, "text/csv; charset=utf-8", CsvDocument.ToBytes(rows));
    }
}
