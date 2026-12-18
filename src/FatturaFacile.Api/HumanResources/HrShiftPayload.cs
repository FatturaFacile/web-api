// <copyright file="HrShiftPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Shifts;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the shift planning.</summary>
public static class HrShiftPayload
{
    /// <summary>Reads the body of <see cref="CreateShiftTypeCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShiftTypeCommand> TypeAsync(JsonElement body, IValidator<CreateShiftTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateShiftTypeCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Category = reader.ReadString(body, "category"),
            StartTime = reader.ReadString(body, "start_time"),
            EndTime = reader.ReadString(body, "end_time"),
            BreakMinutes = reader.ReadInt(body, "break_minutes"),
            IsPaidAbsence = reader.ReadBoolean(body, "is_paid_absence"),
            Color = reader.ReadString(body, "color"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateShiftTypeCommand"/>.</summary>
    /// <param name="id">The shift type.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateShiftTypeCommand> TypeChangeAsync(Guid id, JsonElement body, IValidator<UpdateShiftTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateShiftTypeCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Category = reader.ReadString(body, "category"),
            StartTime = reader.ReadString(body, "start_time"),
            EndTime = reader.ReadString(body, "end_time"),
            BreakMinutes = reader.ReadInt(body, "break_minutes"),
            IsPaidAbsence = reader.ReadBoolean(body, "is_paid_absence"),
            Color = reader.ReadString(body, "color"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateShiftSequenceCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShiftSequenceCommand> SequenceAsync(JsonElement body, IValidator<CreateShiftSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateShiftSequenceCommand
        {
            Name = reader.ReadString(body, "name"),
            Pattern = reader.ReadString(body, "pattern"),
            Steps = reader.ReadNullableGuidList(body, "steps"),
            SkipHolidays = reader.ReadBoolean(body, "skip_holidays"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AssignShiftSequenceCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignShiftSequenceCommand> AssignAsync(JsonElement body, IValidator<AssignShiftSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignShiftSequenceCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            ShiftSequenceId = reader.ReadGuid(body, "shift_sequence_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            OffsetDays = reader.ReadInt(body, "offset_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateShiftExceptionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShiftExceptionCommand> ExceptionAsync(JsonElement body, IValidator<CreateShiftExceptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateShiftExceptionCommand
        {
            ExceptionDate = reader.ReadDateOnly(body, "exception_date"),
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            ShiftTypeId = reader.ReadGuid(body, "shift_type_id"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateStaffingNeedCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateStaffingNeedCommand> NeedAsync(JsonElement body, IValidator<CreateStaffingNeedCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateStaffingNeedCommand
        {
            DepartmentId = reader.ReadGuid(body, "department_id"),
            ShiftTypeId = reader.ReadGuid(body, "shift_type_id"),
            DayKind = reader.ReadString(body, "day_kind"),
            RequiredCount = reader.ReadInt(body, "required_count"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateShiftCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShiftCommand> ShiftAsync(JsonElement body, IValidator<CreateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateShiftCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            ShiftTypeId = reader.ReadGuid(body, "shift_type_id"),
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateShiftCommand"/>.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateShiftCommand> ShiftChangeAsync(Guid id, JsonElement body, IValidator<UpdateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateShiftCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            ShiftTypeId = reader.ReadGuid(body, "shift_type_id"),
            WorkDate = reader.ReadDateOnly(body, "work_date"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateShiftsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateShiftsCommand> GenerateAsync(JsonElement body, IValidator<GenerateShiftsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateShiftsCommand
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
            EmployeeIds = reader.ReadNullableGuidList(body, "employee_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PublishShiftsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PublishShiftsCommand> PublishAsync(JsonElement body, IValidator<PublishShiftsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PublishShiftsCommand
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            AcknowledgementReason = reader.ReadString(body, "acknowledgement_reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
