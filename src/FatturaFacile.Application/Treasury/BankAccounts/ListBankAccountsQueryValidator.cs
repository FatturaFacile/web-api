// <copyright file="ListBankAccountsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.BankAccounts;

/// <summary>
/// Validates <see cref="ListBankAccountsQuery"/>.
/// </summary>
public sealed class ListBankAccountsQueryValidator : AbstractValidator<ListBankAccountsQuery>
{
    private const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListBankAccountsQueryValidator"/> class.
    /// </summary>
    public ListBankAccountsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Currency) && query.Currency.Length != CurrencyLength)
            {
                ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
            }
        });
    }
}
