// <copyright file="CreditLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FluentValidation.Results;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>The rules of a credit line (Laravel "SaveCreditLineRequest").</summary>
public static class CreditLineRules
{
    private static readonly string[] Currencies = ["EUR", "CHF"];

    /// <summary>Checks the changeable fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="required">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, ICreditLineBody body, Presence required)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Amount(failures, "granted_limit_amount", body.GrantedLimitAmount, required, 0m, 9_999_999_999m);
        ContractRules.Amount(failures, "interest_rate_percentage", body.InterestRatePercentage, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, "commission_fee_amount", body.CommissionFeeAmount, Presence.Optional, 0m, 999_999_999_999m);
        ContractRules.Amount(failures, "advance_percentage", body.AdvancePercentage, Presence.Optional, 1m, 100m);
        ContractRules.OneOf(failures, "currency", body.Currency, required, Currencies);
        if (body.ValidTo.Value < body.ValidFrom.Value)
        {
            ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
        }
    }

    /// <summary>Copies the sent fields to a line; a null leaves the amounts and the flag as they are.</summary>
    /// <param name="line">The line.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(BankCreditLine line, ICreditLineBody body)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(body);
        line.GrantedLimitAmount = Math.Round(body.GrantedLimitAmount.Value ?? line.GrantedLimitAmount, 2, MidpointRounding.AwayFromZero);
        line.InterestRatePercentage = body.InterestRatePercentage.Value ?? line.InterestRatePercentage;
        line.CommissionFeeAmount = body.CommissionFeeAmount.Value ?? line.CommissionFeeAmount;
        line.AdvancePercentage = body.AdvancePercentage.Value ?? line.AdvancePercentage;
        line.Currency = body.Currency.Value ?? line.Currency;
        line.ValidFrom = body.ValidFrom.HasValue ? body.ValidFrom.Value : line.ValidFrom;
        line.ValidTo = body.ValidTo.HasValue ? body.ValidTo.Value : line.ValidTo;
        line.IsActive = body.IsActive.Value ?? line.IsActive;
        line.AvailableAmount = line.GrantedLimitAmount - line.UtilizedAmount;
    }
}
