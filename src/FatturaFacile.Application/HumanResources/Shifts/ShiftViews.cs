// <copyright file="ShiftViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The shapes in which shifts are shown.</summary>
public static class ShiftViews
{
    /// <summary>Shows a shift as a cell of the board or of the own plan.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="type">The shift type.</param>
    /// <returns>The cell as the board shows it.</returns>
    public static ShiftCellDto Cell(Shift shift, ShiftType? type)
    {
        ArgumentNullException.ThrowIfNull(shift);
        return new ShiftCellDto
        {
            Id = shift.Id,
            WorkDate = shift.WorkDate,
            ShiftTypeId = shift.ShiftTypeId,
            Code = type?.Code,
            Name = type?.Name,
            Category = type?.Category,
            StartsAt = shift.StartsAt is { } start ? TimeClock.Format(start) : null,
            EndsAt = shift.EndsAt is { } end ? TimeClock.Format(end) : null,
            BreakMinutes = shift.BreakMinutes,
            PlannedMinutes = shift.PlannedMinutes,
            Status = shift.Status,
            Source = shift.Source,
        };
    }

    /// <summary>Shows a shift.</summary>
    /// <param name="shift">The shift.</param>
    /// <returns>The shift as the API shows it.</returns>
    public static ShiftDto ShiftOf(Shift shift)
    {
        ArgumentNullException.ThrowIfNull(shift);
        return new ShiftDto
        {
            Id = shift.Id,
            EmployeeId = shift.EmployeeId,
            DepartmentId = shift.DepartmentId,
            ShiftTypeId = shift.ShiftTypeId,
            WorkDate = shift.WorkDate,
            StartsAt = shift.StartsAt is { } start ? TimeClock.Format(start) : null,
            EndsAt = shift.EndsAt is { } end ? TimeClock.Format(end) : null,
            BreakMinutes = shift.BreakMinutes,
            PlannedMinutes = shift.PlannedMinutes,
            Status = shift.Status,
            Source = shift.Source,
            ShiftPublicationId = shift.ShiftPublicationId,
            Note = shift.Note,
        };
    }

    /// <summary>Shows a shift type; a type without a tenant is shared by every company.</summary>
    /// <param name="type">The shift type.</param>
    /// <returns>The type as the API shows it.</returns>
    public static ShiftTypeDto TypeOf(ShiftType type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return new ShiftTypeDto
        {
            Id = type.Id,
            Code = type.Code,
            Name = type.Name,
            Category = type.Category,
            StartTime = type.StartTime?.ToString(ShiftValidation.TimeFormat, CultureInfo.InvariantCulture),
            EndTime = type.EndTime?.ToString(ShiftValidation.TimeFormat, CultureInfo.InvariantCulture),
            BreakMinutes = type.BreakMinutes,
            IsPaidAbsence = type.IsPaidAbsence,
            Color = type.Color,
            IsActive = type.IsActive,
            IsShared = type.TenantId is null,
        };
    }

    /// <summary>Shows a sequence with its assignments.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <param name="assignments">The assignments of the sequence.</param>
    /// <returns>The sequence as the API shows it.</returns>
    public static ShiftSequenceDto SequenceOf(ShiftSequence sequence, IEnumerable<ShiftSequenceAssignment> assignments)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        ArgumentNullException.ThrowIfNull(assignments);
        return new ShiftSequenceDto
        {
            Id = sequence.Id,
            Name = sequence.Name,
            Pattern = sequence.Pattern,
            Steps = ShiftSteps.Read(sequence.Steps),
            SkipHolidays = sequence.SkipHolidays,
            IsActive = sequence.IsActive,
            Assignments = [.. assignments.OrderBy(x => x.StartDate).ThenBy(x => x.Id).Select(AssignmentOf)],
        };
    }

    /// <summary>Shows an assignment of a sequence.</summary>
    /// <param name="assignment">The assignment.</param>
    /// <returns>The assignment as the API shows it.</returns>
    public static ShiftSequenceAssignmentDto AssignmentOf(ShiftSequenceAssignment assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        return new ShiftSequenceAssignmentDto
        {
            Id = assignment.Id,
            EmployeeId = assignment.EmployeeId,
            ShiftSequenceId = assignment.ShiftSequenceId,
            StartDate = assignment.StartDate,
            EndDate = assignment.EndDate,
            OffsetDays = assignment.OffsetDays,
        };
    }

    /// <summary>Shows an exception of the plan.</summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The exception as the API shows it.</returns>
    public static ShiftExceptionDto ExceptionOf(ShiftException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return new ShiftExceptionDto
        {
            Id = exception.Id,
            ExceptionDate = exception.ExceptionDate,
            EmployeeId = exception.EmployeeId,
            DepartmentId = exception.DepartmentId,
            ShiftTypeId = exception.ShiftTypeId,
            Reason = exception.Reason,
        };
    }

    /// <summary>Shows a staffing need.</summary>
    /// <param name="need">The need.</param>
    /// <returns>The need as the API shows it.</returns>
    public static StaffingNeedDto NeedOf(StaffingNeed need)
    {
        ArgumentNullException.ThrowIfNull(need);
        return new StaffingNeedDto
        {
            Id = need.Id,
            DepartmentId = need.DepartmentId,
            ShiftTypeId = need.ShiftTypeId,
            DayKind = need.DayKind,
            RequiredCount = need.RequiredCount,
            ValidFrom = need.ValidFrom,
            ValidTo = need.ValidTo,
        };
    }

    /// <summary>Shows a publication.</summary>
    /// <param name="publication">The publication.</param>
    /// <returns>The publication as the API shows it.</returns>
    public static ShiftPublicationDto PublicationOf(ShiftPublication publication)
    {
        ArgumentNullException.ThrowIfNull(publication);
        return new ShiftPublicationDto
        {
            Id = publication.Id,
            PeriodFrom = publication.PeriodFrom,
            PeriodTo = publication.PeriodTo,
            DepartmentId = publication.DepartmentId,
            ShiftCount = publication.ShiftCount,
            EmployeeCount = publication.EmployeeCount,
            Violations = ShiftViolationJson.Read(publication.Violations),
            AcknowledgementReason = publication.AcknowledgementReason,
            PublishedBy = publication.PublishedBy,
            PublishedAt = TimeClock.FormatUtc(publication.PublishedAt),
        };
    }
}
