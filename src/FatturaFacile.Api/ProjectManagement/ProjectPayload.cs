// <copyright file="ProjectPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the request bodies of the projects module.</summary>
public static class ProjectPayload
{
    /// <summary>Reads the opening of a project.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateProjectCommand> CreationAsync(JsonElement body, IValidator<CreateProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateProjectCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            PortfolioId = reader.ReadGuid(body, "portfolio_id").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
            ParentProjectId = reader.ReadGuid(body, "parent_project_id").Value,
            ProjectNumber = reader.ReadString(body, "project_number").Value,
            ProjectType = reader.ReadString(body, "project_type").Value,
            Currency = reader.ReadString(body, "currency").Value?.ToUpperInvariant(),
            Phases = Phases(reader, body),
            Milestones = Milestones(reader, body),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            ProjectManagerUserId = reader.ReadGuid(body, "project_manager_user_id"),
            BillingMethod = reader.ReadString(body, "billing_method"),
            RevenueRecognitionMethod = reader.ReadString(body, "revenue_recognition_method"),
            CupCode = reader.ReadString(body, "cup_code"),
            CigCode = reader.ReadString(body, "cig_code"),
            SdiReferenceBlock = reader.ReadString(body, "sdi_reference_block"),
            SectorType = reader.ReadString(body, "sector_type"),
            WorkingDaysMask = reader.ReadString(body, "working_days_mask"),
            NonWorkingDates = reader.ReadStringList(body, "non_working_dates"),
            AutoSchedule = reader.ReadBoolean(body, "auto_schedule"),
            TargetMarginPercent = reader.ReadDecimal(body, "target_margin_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateProjectCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateProjectCommand
        {
            Id = id,
            ProgressPercentage = reader.ReadDecimal(body, "progress_percentage"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            ProjectManagerUserId = reader.ReadGuid(body, "project_manager_user_id"),
            BillingMethod = reader.ReadString(body, "billing_method"),
            RevenueRecognitionMethod = reader.ReadString(body, "revenue_recognition_method"),
            CupCode = reader.ReadString(body, "cup_code"),
            CigCode = reader.ReadString(body, "cig_code"),
            SdiReferenceBlock = reader.ReadString(body, "sdi_reference_block"),
            SectorType = reader.ReadString(body, "sector_type"),
            WorkingDaysMask = reader.ReadString(body, "working_days_mask"),
            NonWorkingDates = reader.ReadStringList(body, "non_working_dates"),
            AutoSchedule = reader.ReadBoolean(body, "auto_schedule"),
            TargetMarginPercent = reader.ReadDecimal(body, "target_margin_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new task.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaskCommand> TaskCreationAsync(Guid projectId, JsonElement body, IValidator<CreateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaskCommand
        {
            ProjectId = projectId,
            TaskNumber = reader.ReadString(body, "task_number").Value,
            IsMilestoneDriver = reader.ReadBoolean(body, "is_milestone_driver").Value,
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            WbsCode = reader.ReadString(body, "wbs_code"),
            SortOrder = reader.ReadInt(body, "sort_order"),
            PhaseId = reader.ReadGuid(body, "project_phase_id"),
            MilestoneId = reader.ReadGuid(body, "project_milestone_id"),
            ParentTaskId = reader.ReadGuid(body, "parent_task_id"),
            Status = reader.ReadString(body, "status"),
            Priority = reader.ReadString(body, "priority"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            EstimatedHours = reader.ReadDecimal(body, "estimated_hours"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateTaskCommand> TaskChangeAsync(Guid id, JsonElement body, IValidator<UpdateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTaskCommand
        {
            Id = id,
            ActualStartDate = reader.ReadDateOnly(body, "actual_start_date"),
            ActualEndDate = reader.ReadDateOnly(body, "actual_end_date"),
            ProgressPercentage = reader.ReadDecimal(body, "progress_percentage"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            WbsCode = reader.ReadString(body, "wbs_code"),
            SortOrder = reader.ReadInt(body, "sort_order"),
            PhaseId = reader.ReadGuid(body, "project_phase_id"),
            MilestoneId = reader.ReadGuid(body, "project_milestone_id"),
            ParentTaskId = reader.ReadGuid(body, "parent_task_id"),
            Status = reader.ReadString(body, "status"),
            Priority = reader.ReadString(body, "priority"),
            PlannedStartDate = reader.ReadDateOnly(body, "planned_start_date"),
            PlannedEndDate = reader.ReadDateOnly(body, "planned_end_date"),
            EstimatedHours = reader.ReadDecimal(body, "estimated_hours"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional reason of a transition.</summary>
    /// <param name="body">The body, possibly absent.</param>
    /// <returns>The reason.</returns>
    public static string? Reason(JsonElement? body) => body is { } value ? new JsonFieldReader().ReadString(value, "reason").Value : null;

    /// <summary>Reads a status change; the contract names ("Planning", "OnHold") are accepted too.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static ChangeProjectStatusCommand StatusChange(Guid id, JsonElement body)
    {
        var reader = new JsonFieldReader();
        var sent = reader.ReadString(body, "status").Value;
        var key = sent?.Replace("_", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal).Replace(" ", string.Empty, StringComparison.Ordinal);
        var status = key?.ToUpperInvariant() switch
        {
            "PLANNING" or "PLANNED" => "planned",
            "ACTIVE" => "active",
            "ONHOLD" => "on_hold",
            "COMPLETED" => "completed",
            "CANCELLED" or "CANCELED" => "cancelled",
            _ => sent,
        };
        return new ChangeProjectStatusCommand(id, status, reader.ReadString(body, "reason").Value);
    }

    private static string Key(string list, int index, string field) => string.Create(CultureInfo.InvariantCulture, $"{list}.{index}.{field}");

    private static List<PhaseInput> Phases(JsonFieldReader reader, JsonElement body)
    {
        var rows = reader.ReadArray(body, "phases").Value ?? [];
        return
        [
            .. rows.Select((row, index) => new PhaseInput(
                reader.ReadString(row, "name", Key("phases", index, "name")).Value,
                reader.ReadInt(row, "sequence_order", Key("phases", index, "sequence_order")).Value,
                reader.ReadDateOnly(row, "planned_start_date", Key("phases", index, "planned_start_date")).Value,
                reader.ReadDateOnly(row, "planned_end_date", Key("phases", index, "planned_end_date")).Value)),
        ];
    }

    private static List<MilestoneInput> Milestones(JsonFieldReader reader, JsonElement body)
    {
        var rows = reader.ReadArray(body, "milestones").Value ?? [];
        return
        [
            .. rows.Select((row, index) => new MilestoneInput(
                reader.ReadString(row, "name", Key("milestones", index, "name")).Value,
                reader.ReadDateOnly(row, "milestone_date", Key("milestones", index, "milestone_date")).Value,
                reader.ReadDecimal(row, "billing_amount", Key("milestones", index, "billing_amount")).Value,
                reader.ReadDecimal(row, "billing_percentage", Key("milestones", index, "billing_percentage")).Value)),
        ];
    }
}
