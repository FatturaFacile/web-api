// <copyright file="SaveAccountDefaultCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.AccountDefaults;

/// <summary>The rules of <see cref="SaveAccountDefaultCommand"/> (Laravel "AccountDefaultRequest").</summary>
public sealed class SaveAccountDefaultCommandValidator : AbstractValidator<SaveAccountDefaultCommand>
{
    private static readonly string[] AccountTypes = ["asset", "liability", "expense", "revenue"];
    private static readonly string[] Balances = ["debit", "credit"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveAccountDefaultCommandValidator"/> class.
    /// </summary>
    public SaveAccountDefaultCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "account_code", command.AccountCode, Presence.Required, 20);
            ContractRules.Text(failures, "account_name", command.AccountName, Presence.Required, 120);
            ContractRules.OneOf(failures, "account_type", command.AccountType, Presence.Required, AccountTypes);
            ContractRules.OneOf(failures, "normal_balance", command.NormalBalance, Presence.Required, Balances);
        });
    }
}
