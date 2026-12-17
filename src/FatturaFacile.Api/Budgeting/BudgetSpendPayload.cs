// <copyright file="BudgetSpendPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Budgeting.SpendControl;
using FluentValidation;

namespace FatturaFacile.Api.Budgeting;

/// <summary>Reads the JSON bodies of the spend control routes.</summary>
public static class BudgetSpendPayload
{
    /// <summary>Reads a spend check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The query.</returns>
    public static Task<CheckBudgetSpendQuery> CheckAsync(JsonElement body, IValidator<CheckBudgetSpendQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CheckBudgetSpendQuery
        {
            SourceType = reader.ReadString(body, "source_type"),
            Stage = reader.ReadString(body, "stage"),
            Amount = reader.ReadDecimal(body, "amount"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Date = reader.ReadDateOnly(body, "date"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new spend rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBudgetSpendRuleCommand> CreateRuleAsync(JsonElement body, IValidator<CreateBudgetSpendRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBudgetSpendRuleCommand
        {
            Name = reader.ReadString(body, "name"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Mode = reader.ReadString(body, "mode"),
            ThresholdPercent = reader.ReadDecimal(body, "threshold_percent"),
            DocumentTypes = reader.ReadStringList(body, "document_types"),
            Stages = reader.ReadStringList(body, "stages"),
            EnforceWithoutBudget = reader.ReadBoolean(body, "enforce_without_budget"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a spend rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetSpendRuleCommand> UpdateRuleAsync(Guid id, JsonElement body, IValidator<UpdateBudgetSpendRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBudgetSpendRuleCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Mode = reader.ReadString(body, "mode"),
            ThresholdPercent = reader.ReadDecimal(body, "threshold_percent"),
            DocumentTypes = reader.ReadStringList(body, "document_types"),
            Stages = reader.ReadStringList(body, "stages"),
            EnforceWithoutBudget = reader.ReadBoolean(body, "enforce_without_budget"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an override request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<RequestBudgetOverrideCommand> OverrideAsync(JsonElement body, IValidator<RequestBudgetOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestBudgetOverrideCommand
        {
            Scope = reader.ReadString(body, "scope"),
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            SourceNumber = reader.ReadString(body, "source_number"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            RequestedAmount = reader.ReadDecimal(body, "requested_amount"),
            Reason = reader.ReadString(body, "reason"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Date = reader.ReadDateOnly(body, "date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the decision on an override; the body is optional.</summary>
    /// <param name="id">The override.</param>
    /// <param name="action">approve, reject or cancel.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<DecideBudgetOverrideCommand> DecisionAsync(Guid id, string action, JsonElement? body, IValidator<DecideBudgetOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideBudgetOverrideCommand { Id = id, Action = action };
        if (body is { ValueKind: JsonValueKind.Object } sent)
        {
            command = command with
            {
                Comment = reader.ReadString(sent, "comment"),
                ApprovedAmount = reader.ReadDecimal(sent, "approved_amount"),
                ValidUntil = reader.ReadDateOnly(sent, "valid_until"),
            };
        }

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
