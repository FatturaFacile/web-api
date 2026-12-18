// <copyright file="ExpenseReportAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>
/// Who may do what with an expense report: the employee writes, submits and deletes their own report while it can change;
/// the line manager of the employee or a manager of the company reads, approves and rejects it; managers record the payment.
/// Nobody decides their own report unless the role may approve its own work.
/// </summary>
/// <param name="rights">The management rights.</param>
/// <param name="staff">The people.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ExpenseReportAccess(PrjAccess rights, TimesheetStaff staff, ICurrentUserService currentUser)
{
    /// <summary>Reads the caller.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="ForbiddenAccessException">There is no user.</exception>
    public Guid Me() => currentUser.UserId ?? throw new ForbiddenAccessException();

    /// <summary>Tells whether the caller manages projects.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the caller is a manager.</returns>
    public Task<bool> IsManagerAsync(CancellationToken cancellationToken) => rights.IsManagerAsync(cancellationToken);

    /// <summary>Refuses a caller who may not read the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not read it.</exception>
    public Task EnsureCanViewAsync(PrjExpenseReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return ViewAsync(report, cancellationToken);
    }

    /// <summary>Refuses a caller who is not the employee, or a report that can no longer change.</summary>
    /// <param name="report">The report.</param>
    /// <exception cref="ForbiddenAccessException">The caller is not the employee.</exception>
    /// <exception cref="ConflictException">The report is submitted, approved or paid.</exception>
    public void EnsureCanChange(PrjExpenseReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        EnsureOwner(report);
        if (!PrjExpenseVocabulary.IsEditable(report.Status))
        {
            throw ExpenseErrors.Locked(report.Status);
        }
    }

    /// <summary>Refuses a caller who is not the employee.</summary>
    /// <param name="report">The report.</param>
    /// <exception cref="ForbiddenAccessException">The caller is not the employee.</exception>
    public void EnsureOwner(PrjExpenseReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (report.EmployeeUserId != Me())
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>Refuses a caller who may not approve or reject the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not decide.</exception>
    public Task EnsureCanDecideAsync(PrjExpenseReport report, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return DecideAsync(report, cancellationToken);
    }

    private async Task ViewAsync(PrjExpenseReport report, CancellationToken cancellationToken)
    {
        if (report.EmployeeUserId != Me() && !await ManagesAsync(report, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task DecideAsync(PrjExpenseReport report, CancellationToken cancellationToken)
    {
        if (report.EmployeeUserId == Me() && !await rights.CanApproveOwnWorkAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }

        if (!await ManagesAsync(report, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task<bool> ManagesAsync(PrjExpenseReport report, CancellationToken cancellationToken) =>
        await rights.IsManagerAsync(cancellationToken).ConfigureAwait(false)
        || await staff.LineManagerAsync(report.EmployeeUserId, cancellationToken).ConfigureAwait(false) == Me();
}
