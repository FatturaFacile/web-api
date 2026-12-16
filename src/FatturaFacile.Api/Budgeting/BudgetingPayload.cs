// <copyright file="BudgetingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.Versions;
using FluentValidation;

namespace FatturaFacile.Api.Budgeting;

/// <summary>Reads the bodies of the budgeting endpoints, keeping the difference between a missing and a null field.</summary>
public static class BudgetingPayload
{
    /// <summary>Reads a new version.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBudgetVersionCommand> CreateVersionAsync(JsonElement body, IValidator<CreateBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateBudgetVersionCommand)Version(reader, body, new CreateBudgetVersionCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetVersionCommand> UpdateVersionAsync(Guid id, JsonElement body, IValidator<UpdateBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateBudgetVersionCommand)Version(reader, body, new UpdateBudgetVersionCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a copy.</summary>
    /// <param name="id">The copied version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CopyBudgetVersionCommand> CopyVersionAsync(Guid id, JsonElement body, IValidator<CopyBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CopyBudgetVersionCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            VersionType = reader.ReadString(body, "version_type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a step of the approval; the body is optional.</summary>
    /// <param name="id">The version.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideBudgetVersionCommand> DecisionAsync(Guid id, string action, JsonElement? body, IValidator<DecideBudgetVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideBudgetVersionCommand
        {
            Id = id,
            Action = action,
            Comment = body is { } element ? reader.ReadString(element, "comment") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new line.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBudgetLineCommand> SaveLineAsync(Guid versionId, JsonElement body, IValidator<SaveBudgetLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (SaveBudgetLineCommand)Line(reader, body, new SaveBudgetLineCommand { VersionId = versionId });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a line.</summary>
    /// <param name="id">The line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetLineCommand> UpdateLineAsync(Guid id, JsonElement body, IValidator<UpdateBudgetLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateBudgetLineCommand)Line(reader, body, new UpdateBudgetLineCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a spread.</summary>
    /// <param name="versionId">The version.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SpreadBudgetAmountCommand> SpreadAsync(Guid versionId, JsonElement body, IValidator<SpreadBudgetAmountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SpreadBudgetAmountCommand
        {
            VersionId = versionId,
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Notes = reader.ReadString(body, "notes"),
            TotalAmount = reader.ReadDecimal(body, "total_amount"),
            Method = reader.ReadString(body, "method"),
            StartPeriod = reader.ReadInt(body, "start_period"),
            EndPeriod = reader.ReadInt(body, "end_period"),
            Percentages = reader.ReadDecimalList(body, "percentages"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static BudgetVersionFields Version(JsonFieldReader reader, JsonElement body, BudgetVersionFields command) => command with
    {
        Name = reader.ReadString(body, "name"),
        Description = reader.ReadString(body, "description"),
        FiscalYear = reader.ReadInt(body, "fiscal_year"),
        YearStart = reader.ReadDateOnly(body, "year_start"),
        VersionType = reader.ReadString(body, "version_type"),
        ScenarioKind = reader.ReadString(body, "scenario_kind"),
        Granularity = reader.ReadString(body, "granularity"),
        Currency = reader.ReadString(body, "currency"),
        SeasonalWeights = reader.ReadDecimalList(body, "seasonal_weights"),
    };

    private static BudgetLineFields Line(JsonFieldReader reader, JsonElement body, BudgetLineFields command) => command with
    {
        AccountId = reader.ReadGuid(body, "account_id"),
        CostCenterId = reader.ReadGuid(body, "cost_center_id"),
        ProjectId = reader.ReadGuid(body, "project_id"),
        Notes = reader.ReadString(body, "notes"),
        Period = reader.ReadInt(body, "period"),
        Amount = reader.ReadDecimal(body, "amount"),
        Quantity = reader.ReadDecimal(body, "quantity"),
        UnitPrice = reader.ReadDecimal(body, "unit_price"),
    };
}
