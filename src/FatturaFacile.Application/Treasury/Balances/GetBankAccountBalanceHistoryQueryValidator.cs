// <copyright file="GetBankAccountBalanceHistoryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Validates <see cref="GetBankAccountBalanceHistoryQuery"/> (the inline rules of the Laravel "TreasuryBalanceController::history").
/// </summary>
public sealed class GetBankAccountBalanceHistoryQueryValidator : AbstractValidator<GetBankAccountBalanceHistoryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetBankAccountBalanceHistoryQueryValidator"/> class.
    /// </summary>
    public GetBankAccountBalanceHistoryQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var from = Parse(failures, "from_date", query.FromDate);
            var to = Parse(failures, "to_date", query.ToDate);
            if (from is { } first && to is { } last && last < first)
            {
                ContractRules.Add(failures, "to_date", "The to date field must be a date after or equal to from date.");
            }
        });
    }

    private static DateOnly? Parse(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            return day;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format Y-m-d.");
        return null;
    }
}
