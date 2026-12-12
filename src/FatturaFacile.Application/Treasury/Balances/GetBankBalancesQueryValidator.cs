// <copyright file="GetBankBalancesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Validates <see cref="GetBankBalancesQuery"/> (the inline rules of the Laravel "TreasuryBalanceController::balances").
/// </summary>
public sealed class GetBankBalancesQueryValidator : AbstractValidator<GetBankBalancesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetBankBalancesQueryValidator"/> class.
    /// </summary>
    public GetBankBalancesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Date) && !DateOnly.TryParseExact(query.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "date", "The date field must match the format Y-m-d.");
            }
        });
    }
}
