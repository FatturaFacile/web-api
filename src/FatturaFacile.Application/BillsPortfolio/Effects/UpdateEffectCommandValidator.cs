// <copyright file="UpdateEffectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of <see cref="UpdateEffectCommand"/> (Laravel "UpdateEffectRequest").</summary>
public sealed class UpdateEffectCommandValidator : AbstractValidator<UpdateEffectCommand>
{
    private const int MaxValueDays = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateEffectCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    public UpdateEffectCommandValidator(IRepository<BankAccount> bankAccounts)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        this.Check((command, failures) =>
        {
            ClmValidation.Whole(failures, "value_days", command.ValueDays, Presence.RequiredWhenSent, 0, MaxValueDays);
            EffectDetailRules.Check(failures, command);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            EffectDetailRules.CheckBankAccountAsync(failures, command.BankAccountId, bankAccounts, cancellationToken));
    }
}
