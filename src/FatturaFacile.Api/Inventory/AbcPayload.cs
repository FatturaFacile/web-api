// <copyright file="AbcPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Abc;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the ABC classification commands from request bodies.
/// </summary>
public static class AbcPayload
{
    /// <summary>
    /// Reads the body of the ABC classification preview.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static ClassifyAbcCommand Classify(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ClassifyAbcCommand
        {
            PeriodDays = reader.ReadInt(body, "period_days"),
            AShare = reader.ReadDecimal(body, "a_share"),
            BShare = reader.ReadDecimal(body, "b_share"),
        };
    }

    /// <summary>
    /// Reads the body of an ABC run.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateAbcRunCommand Run(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateAbcRunCommand
        {
            PeriodDays = reader.ReadInt(body, "period_days"),
            AShare = reader.ReadDecimal(body, "a_share"),
            BShare = reader.ReadDecimal(body, "b_share"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Apply = reader.ReadBoolean(body, "apply"),
        };
    }

    /// <summary>
    /// Reads the body of an ABC override.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateAbcOverrideCommand Override(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateAbcOverrideCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            AbcClass = reader.ReadString(body, "abc_class"),
            Reason = reader.ReadString(body, "reason"),
        };
    }
}
