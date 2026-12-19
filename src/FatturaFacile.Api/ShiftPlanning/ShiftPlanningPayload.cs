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
}
