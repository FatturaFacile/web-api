// <copyright file="ValidateTimesheetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="ValidateTimesheetCommand"/>: the personnel office acknowledges a day with findings (a law finding, a missing clock
/// out, a punch outside the geofence) so the month can be closed. A new punch or correction on the day reopens the decision.
/// </summary>
/// <param name="sheets">The timesheets.</param>
/// <param name="actors">The caller.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
public sealed class ValidateTimesheetCommandHandler(IRepository<AttTimesheet> sheets, TimeActors actors, AttendanceViews views, TimeProvider clock)
    : IRequestHandler<ValidateTimesheetCommand, AttTimesheetDto>
{
    /// <inheritdoc/>
    public Task<AttTimesheetDto> Handle(ValidateTimesheetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttTimesheetDto> HandleCoreAsync(ValidateTimesheetCommand request, CancellationToken cancellationToken)
    {
        var sheet = await sheets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AttErrors.TimesheetNotFound();
        if (sheet.IsClosed)
        {
            throw AttErrors.PeriodClosed(sheet.WorkDate);
        }

        var note = request.Note.Or(fallback: null);
        sheet.Status = AttTimesheetStatuses.Validated;
        sheet.ValidatedAt = clock.GetUtcNow().UtcDateTime;
        sheet.ValidatedByUserId = actors.RequireUserId();
        sheet.ValidationNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        return views.Timesheet(sheet);
    }
}
