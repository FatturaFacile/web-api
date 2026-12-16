// <copyright file="CashPoolRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The rules of the fields of a cash pool (Laravel "SaveCashPoolRequest").</summary>
public static class CashPoolRules
{
    private const int CodeMaxLength = 40;
    private const int NameMaxLength = 160;
    private const int ReferenceRateMaxLength = 30;
    private const decimal MinRate = -5m;
    private const decimal MaxRate = 100m;
    private const decimal MinSpread = -1000m;
    private const decimal MaxSpread = 5000m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Required on creation; required when sent on a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, CashPoolFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "pool_code", body.PoolCode, Presence.Optional, CodeMaxLength);
        ContractRules.Text(failures, "pool_name", body.PoolName, presence, NameMaxLength);
        _ = ContractRules.Filled(failures, "group_holding_company_id", body.GroupHoldingCompanyId, presence);
        FxRules.CurrencyCode(failures, "currency", body.Currency, presence);
        _ = ContractRules.Filled(failures, "header_master_account_id", body.HeaderMasterAccountId, presence);
        ContractRules.OneOf(failures, "pooling_type", body.PoolingType, presence, FxPoolingTypes.All);
        ContractRules.Amount(failures, "target_balance_amount", body.TargetBalanceAmount, Presence.Optional, min: 0m, max: null);
        if (string.Equals(body.PoolingType.Value, FxPoolingTypes.TargetBalancing, StringComparison.Ordinal) && body.TargetBalanceAmount.Value is null)
        {
            ContractRules.Add(failures, "target_balance_amount", "The target balance amount field is required when pooling type is target_balancing.");
        }

        if (body.DayCountConvention.Value is not null)
        {
            ContractRules.OneOf(failures, "day_count_convention", body.DayCountConvention, Presence.Optional, FxDayCountConventions.All);
        }

        if (body.SafeHarbourEnforcement.Value is not null)
        {
            ContractRules.OneOf(failures, "safe_harbour_enforcement", body.SafeHarbourEnforcement, Presence.Optional, FxSafeHarbourEnforcements.All);
        }

        Rule(failures, "intercompany_lending_rate_rule", body.IntercompanyLendingRateRule, presence);
        Rule(failures, "intercompany_borrowing_rate_rule", body.IntercompanyBorrowingRateRule, presence);
    }

    private static void Rule(ICollection<ValidationFailure> failures, string field, Optional<RateRuleInput?> value, Presence presence)
    {
        if (value.Value is not { HasAnyField: true } rule)
        {
            if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && value.HasValue))
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }

            return;
        }

        ContractRules.Text(failures, field + ".reference_rate", rule.ReferenceRate, Presence.Optional, ReferenceRateMaxLength);
        ContractRules.Amount(failures, field + ".reference_rate_percent", rule.ReferenceRatePercent, Presence.Optional, MinRate, MaxRate);
        ContractRules.Amount(failures, field + ".spread_bps", Widen(rule.SpreadBps), Presence.Optional, MinSpread, MaxSpread);
        ContractRules.Amount(failures, field + ".floor_percent", rule.FloorPercent, Presence.Optional, MinRate, MaxRate);
    }

    private static Optional<decimal?> Widen(Optional<int?> value) =>
        value.HasValue ? new Optional<decimal?>(value.Value) : default;
}
