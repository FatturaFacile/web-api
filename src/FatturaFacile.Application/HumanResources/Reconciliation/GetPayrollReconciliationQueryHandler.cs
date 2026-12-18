// <copyright file="GetPayrollReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Handles <see cref="GetPayrollReconciliationQuery"/>.</summary>
/// <param name="checker">The reconciliation.</param>
public sealed class GetPayrollReconciliationQueryHandler(PayrollReconciliationChecker checker) : IRequestHandler<GetPayrollReconciliationQuery, PayrollReconciliationResult>
{
    private const int DefaultPerPage = 25;

    /// <inheritdoc/>
    public Task<PayrollReconciliationResult> Handle(GetPayrollReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollReconciliationResult> HandleCoreAsync(GetPayrollReconciliationQuery request, CancellationToken cancellationToken)
    {
        var report = await checker.CheckAsync(request.Year, request.Month, cancellationToken).ConfigureAwait(false);
        var (items, page) = report.AnomalyPage(request.Severity, request.Code, request.EmployeeId, request.Page ?? 1, request.PerPage ?? DefaultPerPage);
        var dto = new PayrollReconciliationDto
        {
            Year = report.Year,
            Month = report.Month,
            From = report.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            To = report.To.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ClosingStatus = report.ClosingStatus,
            ClosingId = report.ClosingId,
            Summary = report.Summary(),
            Totals = report.Totals,
            Employees = report.Employees,
            Anomalies = items,
        };
        return new PayrollReconciliationResult(dto, page);
    }
}
