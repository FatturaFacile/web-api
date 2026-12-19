// <copyright file="ExpenseSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The steps the payment of an expense report shares.</summary>
public static class ExpenseSettlement
{
    /// <summary>Moves an approved report to posted and writes it in the history.</summary>
    /// <param name="report">The report.</param>
    /// <param name="actorId">Who does it.</param>
    /// <param name="now">The current time.</param>
    /// <param name="audit">The history.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task PostAsync(ExpenseReport report, Guid actorId, DateTime now, ExpenseAudit audit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(audit);
        ExpenseReportAccess.EnsureCanMove(report, ExpenseReportStatuses.Posted);
        var from = report.Status;
        report.Status = ExpenseReportStatuses.Posted;
        report.PostedAt = now;
        return audit.WriteAsync(report, new ExpenseAuditEntry("posted", actorId, from, report.Status), cancellationToken);
    }
}
