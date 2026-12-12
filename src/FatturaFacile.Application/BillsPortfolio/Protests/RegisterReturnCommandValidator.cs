// <copyright file="RegisterReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Effects;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The rules of <see cref="RegisterReturnCommand"/> (Laravel "RegisterProtestRequest").</summary>
public sealed class RegisterReturnCommandValidator : AbstractValidator<RegisterReturnCommand>
{
    private const decimal MaxFees = 9_999_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterReturnCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="clock">The clock.</param>
    public RegisterReturnCommandValidator(IRepository<BankAccount> bankAccounts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "kind", command.Kind, Presence.Required, DossierKinds.All);
            if (command.EventDate.Value is { } date && date > DateOnly.FromDateTime(clock.UtcNow))
            {
                ContractRules.Add(failures, "event_date", "The event date field must be a date before or equal to today.");
            }

            ContractRules.Text(failures, "reason_code", command.ReasonCode, Presence.Optional, 30);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000);
            ContractRules.Text(failures, "notary_name", command.NotaryName, Presence.Optional, 140);
            ContractRules.Amount(failures, "bank_fees_amount", command.BankFeesAmount, Presence.Optional, 0m, MaxFees);
            ContractRules.Amount(failures, "protest_fees_amount", command.ProtestFeesAmount, Presence.Optional, 0m, MaxFees);
            ContractRules.Amount(failures, "default_interest_amount", command.DefaultInterestAmount, Presence.Optional, 0m, MaxFees);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            EffectDetailRules.CheckBankAccountAsync(failures, command.BankAccountId, bankAccounts, cancellationToken));
    }
}
