// <copyright file="MrpPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.MrpPlanning.Proposals;
using FatturaFacile.Application.MrpPlanning.Runs;
using FatturaFacile.Application.MrpPlanning.Schedule;
using FluentValidation;

namespace FatturaFacile.Api.MrpPlanning;

/// <summary>Reads the bodies of the MRP endpoints.</summary>
public static class MrpPlanningPayload
{
    /// <summary>Reads the settings of a run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExecuteMrpRunCommand> RunAsync(JsonElement body, IValidator<ExecuteMrpRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteMrpRunCommand
        {
            RunMode = reader.ReadString(body, "run_mode").Value,
            PlanningHorizonDays = reader.ReadInt(body, "planning_horizon_days").Value,
            CapacitySchedulingMode = reader.ReadString(body, "capacity_scheduling_mode").Value,
            SchedulingDirection = reader.ReadString(body, "scheduling_direction").Value,
            IncludeCrossBorderCustomsLeadTime = reader.ReadBoolean(body, "include_cross_border_customs_lead_time").Value ?? false,
            ApplySupplierShutdownCalendars = reader.ReadBoolean(body, "apply_supplier_shutdown_calendars").Value ?? false,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the settings of a capacity levelling.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AutoLevelMrpRunCommand> AutoLevelAsync(Guid runId, JsonElement? body, IValidator<AutoLevelMrpRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AutoLevelMrpRunCommand(runId, body is { ValueKind: JsonValueKind.Object } content ? reader.ReadString(content, "scheduling_direction").Value : null);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the new placement of a block.</summary>
    /// <param name="blockId">The block.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RescheduleMrpBlockCommand> RescheduleAsync(Guid blockId, JsonElement body, IValidator<RescheduleMrpBlockCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RescheduleMrpBlockCommand(
            blockId,
            reader.ReadDateOnly(body, "start_date").Value,
            reader.ReadDateOnly(body, "end_date").Value,
            reader.ReadGuid(body, "work_center_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a proposal action.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ActOnMrpProposalsCommand> ActionAsync(JsonElement body, IValidator<ActOnMrpProposalsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ActOnMrpProposalsCommand(reader.ReadStringList(body, "proposal_ids").Value, reader.ReadString(body, "action").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
