// <copyright file="CountPolicyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.CountPolicy;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the counting policy command from a request body.
/// </summary>
public static class CountPolicyPayload
{
    /// <summary>
    /// Reads the body of a counting policy update.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static UpdateCountPolicyCommand Update(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateCountPolicyCommand
        {
            AbcAShare = reader.ReadDecimal(body, "abc_a_share"),
            AbcBShare = reader.ReadDecimal(body, "abc_b_share"),
            AbcPeriodDays = reader.ReadInt(body, "abc_period_days"),
            IntervalDaysA = reader.ReadInt(body, "interval_days_a"),
            IntervalDaysB = reader.ReadInt(body, "interval_days_b"),
            IntervalDaysC = reader.ReadInt(body, "interval_days_c"),
            NewItemClass = reader.ReadString(body, "new_item_class"),
            BlindByDefault = reader.ReadBoolean(body, "blind_by_default"),
            RevealFirstCountOnRecount = reader.ReadBoolean(body, "reveal_first_count_on_recount"),
            RecountThresholdPercent = reader.ReadDecimal(body, "recount_threshold_percent"),
            RecountThresholdValue = reader.ReadDecimal(body, "recount_threshold_value"),
            MaxRecountRounds = reader.ReadInt(body, "max_recount_rounds"),
            ApprovalMode = reader.ReadString(body, "approval_mode"),
            AutoApproveWithinTolerance = reader.ReadBoolean(body, "auto_approve_within_tolerance"),
            Level1ThresholdPercent = reader.ReadDecimal(body, "level1_threshold_percent"),
            Level1ThresholdValue = reader.ReadDecimal(body, "level1_threshold_value"),
            Level2ThresholdPercent = reader.ReadDecimal(body, "level2_threshold_percent"),
            Level2ThresholdValue = reader.ReadDecimal(body, "level2_threshold_value"),
            EnforceSegregationOfDuties = reader.ReadBoolean(body, "enforce_segregation_of_duties"),
            InventoryAccountCode = reader.ReadString(body, "inventory_account_code"),
            GainAccountCode = reader.ReadString(body, "gain_account_code"),
            LossAccountCode = reader.ReadString(body, "loss_account_code"),
        };
    }
}
