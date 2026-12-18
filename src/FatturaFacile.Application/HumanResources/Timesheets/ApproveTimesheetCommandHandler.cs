// <copyright file="ApproveTimesheetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Handles <see cref="ApproveTimesheetCommand"/>.</summary>
/// <param name="timesheets">The timesheets.</param>
/// <param name="views">The views.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveTimesheetCommandHandler(
    IRepository<Timesheet> timesheets,
    TimesheetViews views,
    HrAudit audit,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveTimesheetCommand, TimesheetDto>
{
    /// <inheritdoc/>
    public Task<TimesheetDto> Handle(ApproveTimesheetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimesheetDto> HandleCoreAsync(ApproveTimesheetCommand request, CancellationToken cancellationToken)
    {
        var timesheet = await timesheets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TimeReportErrors.TimesheetNotFound();
        if (!string.Equals(timesheet.Status, TimesheetStatuses.Approved, StringComparison.Ordinal))
        {
            timesheet.Status = TimesheetStatuses.Approved;
            timesheet.IsLocked = false;
            timesheet.ApprovedByUserId = currentUser.UserId;
            timesheet.ApprovedAt = clock.GetUtcNow().UtcDateTime;
            timesheets.Update(timesheet);
            await audit.AppendAsync(
                "HR_TIMESHEET_APPROVED",
                "hr_timesheet",
                timesheet.Id,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["timesheet_number"] = timesheet.TimesheetNumber,
                    ["work_date"] = timesheet.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ["total_labor_cost"] = timesheet.TotalLaborCost,
                    ["status"] = timesheet.Status,
                },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.ViewAsync(timesheet, cancellationToken).ConfigureAwait(false);
    }
}
