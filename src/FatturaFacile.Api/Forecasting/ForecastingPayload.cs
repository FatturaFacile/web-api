// <copyright file="ForecastingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Forecasting;
using FluentValidation;

namespace FatturaFacile.Api.Forecasting;

/// <summary>Reads the bodies of the forecasting requests.</summary>
public static class ForecastingPayload
{
    /// <summary>Reads a training request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<TrainPaymentModelsCommand> ReadTrainAsync(
        JsonElement body,
        IValidator<TrainPaymentModelsCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TrainPaymentModelsCommand(reader.ReadInt(body, "half_life_days").Value, reader.ReadInt(body, "lookback_months").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a simulation request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<SimulateLiquidityCommand> ReadSimulateAsync(
        JsonElement body,
        IValidator<SimulateLiquidityCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var whatIf = reader.ReadStructure(body, "what_if").Value is { } values
            ? new WhatIfDto
            {
                GlobalCustomerDelayShiftDays = reader.ReadInt(values, "global_customer_delay_shift_days", "what_if.global_customer_delay_shift_days").Value ?? 0,
                RevenueGrowthPercentage = reader.ReadDecimal(values, "revenue_growth_percentage", "what_if.revenue_growth_percentage").Value ?? 0m,
                SupplierPaymentExtensionDays = reader.ReadInt(values, "supplier_payment_extension_days", "what_if.supplier_payment_extension_days").Value ?? 0,
                InterestRateDelta = reader.ReadDecimal(values, "interest_rate_delta", "what_if.interest_rate_delta").Value ?? 0m,
            }
            : null;
        var command = new SimulateLiquidityCommand(reader.ReadInt(body, "horizon_days").Value, reader.ReadBoolean(body, "preview").Value, whatIf);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a demand forecast request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateDemandForecastCommand> ReadGenerateAsync(
        JsonElement body,
        IValidator<GenerateDemandForecastCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateDemandForecastCommand(
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadGuid(body, "warehouse_id").Value,
            reader.ReadInt(body, "periods_ahead").Value,
            reader.ReadDecimal(body, "service_level").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an apply request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<ApplyReorderRulesCommand> ReadApplyAsync(
        JsonElement body,
        IValidator<ApplyReorderRulesCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApplyReorderRulesCommand(
            reader.ReadNullableGuidList(body, "forecast_ids").Value,
            reader.ReadNullableGuidList(body, "product_ids").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
