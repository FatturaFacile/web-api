// <copyright file="BudgetLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>The form rules of the budget lines.</summary>
public static class BudgetLineRules
{
    private const decimal MaxAmount = 9_999_999_999_999m;

    private const decimal MaxQuantity = 999_999_999_999m;

    /// <summary>Checks the form of a line.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether every mandatory field has to be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, BudgetLineFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        CheckKey(failures, body, required);
        ClmValidation.Whole(failures, "period", body.Period, required, 1, 12);
        ContractRules.Amount(failures, "amount", body.Amount, required, 0m, MaxAmount);
        ContractRules.Amount(failures, "quantity", body.Quantity, Presence.Optional, 0m, MaxQuantity);
        ContractRules.Amount(failures, "unit_price", body.UnitPrice, Presence.Optional, 0m, MaxQuantity);
    }

    /// <summary>Checks the form of a spread.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, SpreadBudgetAmountCommand body)
    {
        ArgumentNullException.ThrowIfNull(body);
        CheckKey(failures, body, Presence.Required);
        ContractRules.Amount(failures, "total_amount", body.TotalAmount, Presence.Required, 0m, MaxAmount);
        ContractRules.OneOf(failures, "method", body.Method, Presence.Required, BudgetSpreadMethods.All);
        ClmValidation.Whole(failures, "start_period", body.StartPeriod, Presence.Required, 1, 12);
        ClmValidation.Whole(failures, "end_period", body.EndPeriod, Presence.Required, 1, 12);
        if (body.StartPeriod.Value is { } start && body.EndPeriod.Value is { } end && end < start)
        {
            ContractRules.Add(failures, "end_period", "The end period field must be greater than or equal to start period.");
        }

        CheckPercentages(failures, body.Percentages.Value);
    }

    private static void CheckKey(ICollection<ValidationFailure> failures, BudgetLineKeyFields body, Presence required)
    {
        _ = ContractRules.Filled(failures, "account_id", body.AccountId, required);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 500);
    }

    private static void CheckPercentages(ICollection<ValidationFailure> failures, IReadOnlyList<decimal>? percentages)
    {
        if (percentages is null)
        {
            return;
        }

        if (percentages.Count > 12)
        {
            ContractRules.Add(failures, "percentages", "The percentages field must not have more than 12 items.");
        }

        for (var index = 0; index < percentages.Count; index++)
        {
            var key = "percentages." + index.ToString(CultureInfo.InvariantCulture);
            ContractRules.Amount(failures, key, new Optional<decimal?>(percentages[index]), Presence.Required, 0m, 100m);
        }
    }
}
