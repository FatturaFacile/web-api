// <copyright file="ExpenseReportAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Finds an expense report and decides who may see it and change it: the owner and the managers.</summary>
/// <param name="reports">The expense reports.</param>
public sealed class ExpenseReportAccess(IRepository<ExpenseReport> reports)
{
    /// <summary>Tells whether the viewer may see the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="viewer">Who asks.</param>
    /// <returns>True for the owner and the managers.</returns>
    public static bool CanView(ExpenseReport report, ExpenseViewer viewer)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(viewer);
        return viewer.IsManager || report.UserId == viewer.UserId;
    }

    /// <summary>Tells whether the viewer may edit the report now.</summary>
    /// <param name="report">The report.</param>
    /// <param name="viewer">Who asks.</param>
    /// <returns>True when the report is a draft or rejected and the viewer owns it or manages the company.</returns>
    public static bool CanEdit(ExpenseReport report, ExpenseViewer viewer) =>
        CanView(report, viewer) && ExpenseReportStatuses.IsEditable(report.Status);

    /// <summary>Requires the report to be editable.</summary>
    /// <param name="report">The report.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The report was already sent.</exception>
    public static void EnsureEditable(ExpenseReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (!ExpenseReportStatuses.IsEditable(report.Status))
        {
            throw ExpenseErrors.ReportNotEditable();
        }
    }

    /// <summary>Requires the report to be able to take a status.</summary>
    /// <param name="report">The report.</param>
    /// <param name="target">The new status.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The workflow does not allow the move.</exception>
    public static void EnsureCanMove(ExpenseReport report, string target)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (!ExpenseReportStatuses.CanMove(report.Status, target))
        {
            throw ExpenseErrors.ReportInvalidTransition(report.Status, target);
        }
    }

    /// <summary>Finds a report the viewer may see.</summary>
    /// <param name="id">The identifier of the report.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<ExpenseReport> RequireAsync(Guid id, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequireCoreAsync(id, viewer, cancellationToken);
    }

    /// <summary>Finds a report the viewer may see and change (draft or rejected).</summary>
    /// <param name="id">The identifier of the report.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<ExpenseReport> RequireEditableAsync(Guid id, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        var report = await RequireAsync(id, viewer, cancellationToken).ConfigureAwait(false);
        EnsureEditable(report);
        return report;
    }

    private async Task<ExpenseReport> RequireCoreAsync(Guid id, ExpenseViewer viewer, CancellationToken cancellationToken)
    {
        var report = await reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReportNotFound();
        return CanView(report, viewer) ? report : throw ExpenseErrors.Forbidden();
    }
}
