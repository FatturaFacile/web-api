// <copyright file="ShiftPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ShiftPlanning;
using FluentValidation;

namespace FatturaFacile.Api.ShiftPlanning;

/// <summary>Reads the bodies of the shift planning endpoints.</summary>
public static class ShiftPlanningPayload
{
    /// <summary>Reads the body of <see cref="SaveRosterAssignmentCommand"/>.</summary>
    /// <param name="assignmentId">The shift to move, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveRosterAssignmentCommand> AssignmentAsync(Guid? assignmentId, JsonElement body, IValidator<SaveRosterAssignmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveRosterAssignmentCommand
        {
            AssignmentId = assignmentId,
            RosterSchedulePeriodId = reader.ReadGuid(body, "roster_schedule_period_id").Value,
            ShiftDate = reader.ReadDateOnly(body, "shift_date").Value,
            ShiftTemplateId = reader.ReadGuid(body, "shift_template_id").Value,
            EmployeeId = reader.ReadGuid(body, "employee_id").Value,
            RequiredRoleOrSkillId = reader.ReadGuid(body, "required_role_or_skill_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RequestShiftSwapCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestShiftSwapCommand> SwapAsync(JsonElement body, IValidator<RequestShiftSwapCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestShiftSwapCommand
        {
            ShiftAssignmentId = reader.ReadGuid(body, "shift_assignment_id").Value,
            TargetPeerEmployeeId = reader.ReadGuid(body, "target_peer_employee_id").Value,
            TargetShiftAssignmentId = reader.ReadGuid(body, "target_shift_assignment_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RespondToSwapCommand"/>.</summary>
    /// <param name="swapId">The swap request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RespondToSwapCommand> RespondAsync(Guid swapId, JsonElement body, IValidator<RespondToSwapCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RespondToSwapCommand { SwapId = swapId, Decision = reader.ReadString(body, "decision").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateRosterCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateRosterCommand> GenerateAsync(JsonElement body, IValidator<GenerateRosterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateRosterCommand
        {
            LocationOrDepartmentId = reader.ReadGuid(body, "location_or_department_id").Value,
            ProductionLineId = reader.ReadGuid(body, "production_line_id").Value,
            PeriodType = reader.ReadString(body, "period_type").Value,
            StartDate = reader.ReadDateOnly(body, "start_date").Value,
            Jurisdiction = reader.ReadString(body, "jurisdiction").Value,
            Pattern = reader.ReadString(body, "pattern").Value,
            EmployeeIds = reader.ReadNullableGuidList(body, "employee_ids").Value,
            ShiftTemplateIds = reader.ReadNullableGuidList(body, "shift_template_ids").Value,
            SourcePeriodId = reader.ReadGuid(body, "source_period_id").Value,
            OpenSlots = reader.ReadDecimalMap(body, "open_slots").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DecideSwapCommand"/>.</summary>
    /// <param name="swapId">The swap request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideSwapCommand> DecisionAsync(Guid swapId, JsonElement body, IValidator<DecideSwapCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideSwapCommand
        {
            SwapId = swapId,
            Decision = reader.ReadString(body, "decision").Value,
            RejectionReason = reader.ReadString(body, "rejection_reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveShiftTemplateCommand"/>.</summary>
    /// <param name="templateId">The template to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveShiftTemplateCommand> TemplateAsync(Guid? templateId, JsonElement body, IValidator<SaveShiftTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveShiftTemplateCommand
        {
            TemplateId = templateId,
            Code = reader.ReadString(body, "code").Value,
            Name = reader.ReadStringMap(body, "name").Value,
            StartTime = reader.ReadString(body, "start_time").Value,
            EndTime = reader.ReadString(body, "end_time").Value,
            BreakMinutes = reader.ReadInt(body, "break_minutes").Value,
            ColorHex = reader.ReadString(body, "color_hex").Value,
            NightSurchargeApplicable = reader.ReadBoolean(body, "night_surcharge_applicable").Value,
            IsOnCall = reader.ReadBoolean(body, "is_on_call").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
