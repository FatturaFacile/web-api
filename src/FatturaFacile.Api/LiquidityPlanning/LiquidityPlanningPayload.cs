// <copyright file="LiquidityPlanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.ManualItems;
using FatturaFacile.Application.LiquidityPlanning.Scenarios;
using FatturaFacile.Application.LiquidityPlanning.Settings;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.LiquidityPlanning;

/// <summary>Reads the JSON bodies of the liquidity planning forms, reporting values of the wrong type with the validation errors.</summary>
public static class LiquidityPlanningPayload
{
    /// <summary>Reads the settings of the tenant.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateSettingsCommand> SettingsAsync(JsonElement body, IValidator<UpdateSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSettingsCommand
        {
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            ShareCapital = reader.ReadDecimal(body, "share_capital"),
            LegalMinimumCapital = reader.ReadDecimal(body, "legal_minimum_capital"),
            MinimumLiquidity = reader.ReadDecimal(body, "minimum_liquidity"),
            DscrCriticalThreshold = reader.ReadDecimal(body, "dscr_critical_threshold"),
            DscrWarningThreshold = reader.ReadDecimal(body, "dscr_warning_threshold"),
            MaxPfnEbitda = reader.ReadDecimal(body, "max_pfn_ebitda"),
            EbitdaOverride = reader.ReadDecimal(body, "ebitda_override"),
            NetEquityOverride = reader.ReadDecimal(body, "net_equity_override"),
            AlertCooldownHours = reader.ReadInt(body, "alert_cooldown_hours"),
            NotifyEmails = reader.ReadStringList(body, "notify_emails"),
            EmailAlertsEnabled = reader.ReadBoolean(body, "email_alerts_enabled"),
            CollectionBehaviorDays = reader.ReadInt(body, "collection_behavior_days"),
            PayrollMonthlyOverride = reader.ReadDecimal(body, "payroll_monthly_override"),
            PayrollPayDay = reader.ReadInt(body, "payroll_pay_day"),
            TaxMonthlyEstimate = reader.ReadDecimal(body, "tax_monthly_estimate"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new manual forecast item.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateManualItemCommand> ManualItemAsync(JsonElement body, IValidator<CreateManualItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateManualItemCommand
        {
            Label = reader.ReadString(body, "label"),
            Tier = reader.ReadString(body, "tier"),
            Category = reader.ReadString(body, "category"),
            Direction = reader.ReadString(body, "direction"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            FirstDate = reader.ReadDateOnly(body, "first_date"),
            Frequency = reader.ReadString(body, "frequency"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the replacement of a manual forecast item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateManualItemCommand> ManualItemChangeAsync(Guid id, JsonElement body, IValidator<UpdateManualItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateManualItemCommand
        {
            Id = id,
            Label = reader.ReadString(body, "label"),
            Tier = reader.ReadString(body, "tier"),
            Category = reader.ReadString(body, "category"),
            Direction = reader.ReadString(body, "direction"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            FirstDate = reader.ReadDateOnly(body, "first_date"),
            Frequency = reader.ReadString(body, "frequency"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new what-if scenario.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateScenarioCommand> ScenarioAsync(JsonElement body, IValidator<CreateScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateScenarioCommand
        {
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            Levers = Levers(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the replacement of a what-if scenario.</summary>
    /// <param name="id">The scenario.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateScenarioCommand> ScenarioChangeAsync(Guid id, JsonElement body, IValidator<UpdateScenarioCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateScenarioCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            Levers = Levers(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<LeversInput?> Levers(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadStructure(body, "levers");
        return raw.HasValue ? new Optional<LeversInput?>(ReadLevers(reader, raw.Value)) : default;
    }

    private static LeversInput ReadLevers(JsonFieldReader reader, JsonElement? element)
    {
        var levers = element ?? default;
        return new LeversInput
        {
            CollectionDelayDays = reader.ReadInt(levers, "collection_delay_days", "levers.collection_delay_days"),
            CollectionDelaySharePercent = reader.ReadInt(levers, "collection_delay_share_percent", "levers.collection_delay_share_percent"),
            InflowChangePercent = reader.ReadDecimal(levers, "inflow_change_percent", "levers.inflow_change_percent"),
            OutflowChangePercent = reader.ReadDecimal(levers, "outflow_change_percent", "levers.outflow_change_percent"),
            RawMaterialIncreasePercent = reader.ReadDecimal(levers, "raw_material_increase_percent", "levers.raw_material_increase_percent"),
            CapexAccelerationDays = reader.ReadInt(levers, "capex_acceleration_days", "levers.capex_acceleration_days"),
            CapexChangePercent = reader.ReadDecimal(levers, "capex_change_percent", "levers.capex_change_percent"),
            AdditionalFinancingAmount = reader.ReadDecimal(levers, "additional_financing_amount", "levers.additional_financing_amount"),
            AdditionalFinancingDate = reader.ReadDateOnly(levers, "additional_financing_date", "levers.additional_financing_date"),
        };
    }
}
