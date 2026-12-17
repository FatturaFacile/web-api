// <copyright file="TimesheetAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Who the caller is and whose timesheets they may read.</summary>
/// <param name="access">The project rights.</param>
/// <param name="staff">The human resources data.</param>
/// <param name="currentUser">The current user.</param>
public sealed class TimesheetAccess(PrjAccess access, TimesheetStaff staff, ICurrentUserService currentUser)
{
    /// <summary>Reads the caller.</summary>
    /// <returns>The user.</returns>
    /// <exception cref="ForbiddenAccessException">There is no user.</exception>
    public Guid Me() => currentUser.UserId ?? throw new ForbiddenAccessException();

    /// <summary>Picks the person whose data is read: the caller, or for managers and line managers someone else.</summary>
    /// <param name="requested">The requested person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The person.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not do this.</exception>
    public async Task<Guid> ReadableAsync(Guid? requested, CancellationToken cancellationToken)
    {
        var me = Me();
        var person = requested ?? me;
        var allowed = person == me
            || await access.IsManagerAsync(cancellationToken).ConfigureAwait(false)
            || await staff.LineManagerAsync(person, cancellationToken).ConfigureAwait(false) == me;
        return allowed ? person : throw new ForbiddenAccessException();
    }

    /// <summary>Refuses a line manager decision the caller may not take.</summary>
    /// <param name="period">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not do this.</exception>
    public Task EnsureCanDecideAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return DecideWeekAsync(period, cancellationToken);
    }

    /// <summary>Refuses a project manager decision the caller may not take.</summary>
    /// <param name="project">The project.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The caller may not do this.</exception>
    public Task EnsureCanDecideEntryAsync(PrjProject project, PrjTimeEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return DecideEntryAsync(project, entry, cancellationToken);
    }

    private async Task DecideWeekAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        var me = Me();
        if (period.EmployeeUserId == me && !await access.CanApproveOwnWorkAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }

        if (period.LineManagerId != me && !await access.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task DecideEntryAsync(PrjProject project, PrjTimeEntry entry, CancellationToken cancellationToken)
    {
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        if (entry.UserId == Me() && !await access.CanApproveOwnWorkAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }
    }
}
