// <copyright file="BudgetControlPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Budgeting.Actuals;
using FatturaFacile.Application.Budgeting.Settings;
using FluentValidation;

namespace FatturaFacile.Api.Budgeting;

/// <summary>Reads the bodies of the actual volumes and of the settings.</summary>
public static class BudgetControlPayload
{
    /// <summary>Reads an actual volume.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBudgetActualVolumeCommand> VolumeAsync(JsonElement body, IValidator<SaveBudgetActualVolumeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveBudgetActualVolumeCommand
        {
            AccountId = reader.ReadGuid(body, "account_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            Month = reader.ReadString(body, "month"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the settings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetSettingsCommand> SettingsAsync(JsonElement body, IValidator<UpdateBudgetSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBudgetSettingsCommand
        {
            AmberThresholdPercent = reader.ReadDecimal(body, "amber_threshold_percent"),
            RedThresholdPercent = reader.ReadDecimal(body, "red_threshold_percent"),
            OverrideValidityDays = reader.ReadInt(body, "override_validity_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
