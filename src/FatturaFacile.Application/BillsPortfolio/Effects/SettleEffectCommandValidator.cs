// <copyright file="SettleEffectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of <see cref="SettleEffectCommand"/> (Laravel "SettleEffectRequest").</summary>
public sealed class SettleEffectCommandValidator : AbstractValidator<SettleEffectCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SettleEffectCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="clock">The clock.</param>
    public SettleEffectCommandValidator(IRepository<BankAccount> bankAccounts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            if (command.SettledAt.Value is { } date && date > DateOnly.FromDateTime(clock.UtcNow))
            {
                ContractRules.Add(failures, "settled_at", "The settled at field must be a date before or equal to today.");
            }

            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            EffectDetailRules.CheckBankAccountAsync(failures, command.BankAccountId, bankAccounts, cancellationToken));
    }
}
