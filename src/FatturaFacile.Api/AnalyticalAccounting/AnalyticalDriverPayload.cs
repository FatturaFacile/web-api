// <copyright file="AnalyticalDriverPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticalAccounting.Derivation;
using FatturaFacile.Application.AnalyticalAccounting.Drivers;
using FluentValidation;

namespace FatturaFacile.Api.AnalyticalAccounting;

/// <summary>Reads the JSON bodies of the allocation drivers, their values and the derivation test, reporting values of the wrong type with the validation errors.</summary>
public static class AnalyticalDriverPayload
{
    /// <summary>Reads a new allocation driver.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateDriverCommand> DriverAsync(JsonElement body, IValidator<CreateDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDriverCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            DriverType = reader.ReadString(body, "driver_type"),
            Unit = reader.ReadString(body, "unit"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an allocation driver.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateDriverCommand> DriverChangeAsync(Guid id, JsonElement body, IValidator<UpdateDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDriverCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            DriverType = reader.ReadString(body, "driver_type"),
            Unit = reader.ReadString(body, "unit"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the values of a driver for a month.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SaveDriverValuesCommand> ValuesAsync(Guid id, JsonElement body, IValidator<SaveDriverValuesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDriverValuesCommand
        {
            DriverId = id,
            PeriodKey = reader.ReadString(body, "period_key"),
            Values = reader.ReadArray(body, "values").Select((row, index) => ReadValue(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the criteria and the chosen dimensions of a derivation test.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<TestDerivationQuery> DerivationAsync(JsonElement body, IValidator<TestDerivationQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        _ = reader.ReadObject(body, "explicit");
        var chosen = body.ValueKind == JsonValueKind.Object && body.TryGetProperty("explicit", out var explicitBody) && explicitBody.ValueKind == JsonValueKind.Object
            ? new DerivationDimensions(
                reader.ReadGuid(explicitBody, "cost_center_id", "explicit.cost_center_id").Value,
                reader.ReadGuid(explicitBody, "profit_center_id", "explicit.profit_center_id").Value,
                reader.ReadGuid(explicitBody, "project_id", "explicit.project_id").Value,
                reader.ReadGuid(explicitBody, "product_line_id", "explicit.product_line_id").Value,
                reader.ReadString(explicitBody, "cost_element_type", "explicit.cost_element_type").Value)
            : new DerivationDimensions();
        var query = new TestDerivationQuery(
            reader.ReadDateOnly(body, "date").Value,
            reader.ReadGuid(body, "accounting_cause_id").Value,
            reader.ReadString(body, "journal_type").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadGuid(body, "product_category_id").Value,
            reader.ReadGuid(body, "account_id").Value,
            reader.ReadString(body, "counterparty_type").Value,
            reader.ReadGuid(body, "counterparty_id").Value,
            chosen);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static DriverValueInput ReadValue(JsonFieldReader reader, JsonElement row, int index)
    {
        var key = "values." + index.ToString(CultureInfo.InvariantCulture);
        return new DriverValueInput(
            reader.ReadGuid(row, "analytical_center_id", key + ".analytical_center_id").Value,
            reader.ReadDecimal(row, "value", key + ".value").Value);
    }
}
