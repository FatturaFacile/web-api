// <copyright file="BudgetPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Budgeting.Cells;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Revisions;
using FluentValidation;

namespace FatturaFacile.Api.Budgeting;

/// <summary>Reads the bodies of the drivers, the grid and the version family of the budgets.</summary>
public static class BudgetPlanningPayload
{
    /// <summary>Reads a new driver.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBudgetDriverCommand> CreateDriverAsync(Guid versionId, JsonElement body, IValidator<CreateBudgetDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateBudgetDriverCommand)Driver(reader, body, new CreateBudgetDriverCommand { VersionId = versionId });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a driver.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetDriverCommand> UpdateDriverAsync(Guid id, JsonElement body, IValidator<UpdateBudgetDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateBudgetDriverCommand)Driver(reader, body, new UpdateBudgetDriverCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cells of a grid save.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBudgetGridCommand> SaveGridAsync(Guid versionId, JsonElement body, IValidator<SaveBudgetGridCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var cells = reader.ReadArray(body, "cells");
        var command = new SaveBudgetGridCommand
        {
            VersionId = versionId,
            Cells = cells.Value is { } items
                ? new([.. items.Select((item, index) => Cell(reader, item, "cells." + index.ToString(CultureInfo.InvariantCulture) + "."))])
                : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a reforecast.</summary>
    /// <param name="id">The base version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReforecastBudgetVersionCommand> ReforecastAsync(Guid id, JsonElement body, IValidator<ReforecastBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReforecastBudgetVersionCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            FromPeriod = reader.ReadInt(body, "from_period"),
            Mode = reader.ReadString(body, "mode"),
            AdjustmentPercent = reader.ReadDecimal(body, "adjustment_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a revision.</summary>
    /// <param name="id">The approved budget.</param>
    /// <param name="nameSuffix">The translated suffix of the default name.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReviseBudgetVersionCommand> ReviseAsync(Guid id, string nameSuffix, JsonElement body, IValidator<ReviseBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReviseBudgetVersionCommand
        {
            Id = id,
            NameSuffix = nameSuffix,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a scenario.</summary>
    /// <param name="id">The base version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBudgetScenarioCommand> ScenarioAsync(Guid id, JsonElement body, IValidator<CreateBudgetScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBudgetScenarioCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            ScenarioKind = reader.ReadString(body, "scenario_kind"),
            AdjustmentPercent = reader.ReadDecimal(body, "adjustment_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a transfer between lines.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransferBudgetAmountCommand> TransferAsync(Guid versionId, JsonElement body, IValidator<TransferBudgetAmountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransferBudgetAmountCommand
        {
            VersionId = versionId,
            From = End(reader, body, "from"),
            To = End(reader, body, "to"),
            Period = reader.ReadInt(body, "period"),
            Amount = reader.ReadDecimal(body, "amount"),
            Comment = reader.ReadString(body, "comment"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a roll forward; the body is optional.</summary>
    /// <param name="id">The rolling forecast.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RollForwardBudgetVersionCommand> RollForwardAsync(Guid id, JsonElement? body, IValidator<RollForwardBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RollForwardBudgetVersionCommand { Id = id };
        if (body is { } element)
        {
            command = command with
            {
                Name = reader.ReadString(element, "name"),
                ShiftMonths = reader.ReadInt(element, "shift_months"),
                AdjustmentPercent = reader.ReadDecimal(element, "adjustment_percent"),
            };
        }

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static BudgetDriverFields Driver(JsonFieldReader reader, JsonElement body, BudgetDriverFields command) => command with
    {
        Name = reader.ReadString(body, "name"),
        AccountId = reader.ReadGuid(body, "account_id"),
        CostCenterId = reader.ReadGuid(body, "cost_center_id"),
        ProjectId = reader.ReadGuid(body, "project_id"),
        Quantity = reader.ReadDecimal(body, "quantity"),
        Rate = reader.ReadDecimal(body, "rate"),
        SpreadMethod = reader.ReadString(body, "spread_method"),
        Percentages = reader.ReadDecimalList(body, "percentages"),
        StartPeriod = reader.ReadInt(body, "start_period"),
        EndPeriod = reader.ReadInt(body, "end_period"),
        IsActive = reader.ReadBoolean(body, "is_active"),
    };

    private static BudgetGridCellFields Cell(JsonFieldReader reader, JsonElement item, string prefix) => new()
    {
        AccountId = reader.ReadGuid(item, "account_id", prefix + "account_id"),
        CostCenterId = reader.ReadGuid(item, "cost_center_id", prefix + "cost_center_id"),
        ProjectId = reader.ReadGuid(item, "project_id", prefix + "project_id"),
        Slot = reader.ReadInt(item, "slot", prefix + "slot"),
        Amount = reader.ReadDecimal(item, "amount", prefix + "amount"),
        Quantity = reader.ReadDecimal(item, "quantity", prefix + "quantity"),
        UnitPrice = reader.ReadDecimal(item, "unit_price", prefix + "unit_price"),
        Notes = reader.ReadString(item, "notes", prefix + "notes"),
    };

    private static BudgetTransferEnd? End(JsonFieldReader reader, JsonElement body, string name) =>
        reader.ReadStructure(body, name).Value is { ValueKind: JsonValueKind.Object } end
            ? new BudgetTransferEnd
            {
                AccountId = reader.ReadGuid(end, "account_id", name + ".account_id"),
                CostCenterId = reader.ReadGuid(end, "cost_center_id", name + ".cost_center_id"),
                ProjectId = reader.ReadGuid(end, "project_id", name + ".project_id"),
            }
            : null;
}
