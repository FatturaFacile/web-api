// <copyright file="GetTreasuryKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.BankAccounts;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Kpis;

/// <summary>
/// Validates <see cref="GetTreasuryKpisQuery"/>, worded like the Laravel request validation.
/// </summary>
public sealed class GetTreasuryKpisQueryValidator : AbstractValidator<GetTreasuryKpisQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetTreasuryKpisQueryValidator"/> class.
    /// </summary>
    public GetTreasuryKpisQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.AsOfDate) && !DateOnly.TryParseExact(query.AsOfDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "as_of_date", "The as of date field must match the format Y-m-d.");
            }

            if (!string.IsNullOrEmpty(query.PeriodDays))
            {
                if (!int.TryParse(query.PeriodDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var period))
                {
                    ContractRules.Add(failures, "period_days", "The period days field must be an integer.");
                }
                else if (period < GetTreasuryKpisQuery.MinPeriodDays)
                {
                    ContractRules.Add(failures, "period_days", $"The period days field must be at least {GetTreasuryKpisQuery.MinPeriodDays.ToString(CultureInfo.InvariantCulture)}.");
                }
                else if (period > GetTreasuryKpisQuery.MaxPeriodDays)
                {
                    ContractRules.Add(failures, "period_days", $"The period days field must not be greater than {GetTreasuryKpisQuery.MaxPeriodDays.ToString(CultureInfo.InvariantCulture)}.");
                }
            }

            if (!string.IsNullOrEmpty(query.Currency) && !BankAccountPatterns.IsCurrency(query.Currency))
            {
                ContractRules.Add(failures, "currency", query.Currency.Length == 3 ? "The currency field must only contain letters." : "The currency field must be 3 characters.");
            }
        });
    }
}
