// <copyright file="CreateCashRegisterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Validates <see cref="CreateCashRegisterCommand"/>, worded like the Laravel "StoreCashRegisterRequest".
/// </summary>
public sealed class CreateCashRegisterCommandValidator : AbstractValidator<CreateCashRegisterCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCashRegisterCommandValidator"/> class.
    /// </summary>
    /// <param name="registers">The cash registers.</param>
    /// <param name="ledgerAccounts">The ledger accounts.</param>
    public CreateCashRegisterCommandValidator(IRepository<CashRegister> registers, IRepository<LedgerAccount> ledgerAccounts)
    {
        ArgumentNullException.ThrowIfNull(registers);
        ArgumentNullException.ThrowIfNull(ledgerAccounts);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, CashRegister.CodeMaxLength);
            ContractRules.Text(failures, "name", command.Name, Presence.Required, CashRegister.NameMaxLength);
            TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            _ = ContractRules.Filled(failures, "gl_account_id", command.GlAccountId, Presence.Required);
            ContractRules.Amount(failures, "opening_balance", command.OpeningBalance, Presence.Optional, 0m, TreasuryRules.MaxAmount);
            TreasuryRules.TwoDecimals(failures, "opening_balance", command.OpeningBalance);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Code.Value is { Length: > 0 } code && await registers.AnyAsync(r => r.Code == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }

            if (command.GlAccountId.Value is { } accountId && !await ledgerAccounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "gl_account_id", "The selected gl account id is invalid.");
            }
        });
    }
}
