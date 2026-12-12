// <copyright file="RenewEffectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The rules of <see cref="RenewEffectCommand"/> (Laravel "RenewEffectRequest").</summary>
public sealed class RenewEffectCommandValidator : AbstractValidator<RenewEffectCommand>
{
    private const decimal MaxAmount = 9_999_999_999m;
    private const decimal MaxStamp = 9_999_999m;
    private const int MaxDays = 1825;

    /// <summary>
    /// Initializes a new instance of the <see cref="RenewEffectCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="clock">The clock.</param>
    public RenewEffectCommandValidator(IRepository<BankAccount> bankAccounts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            _ = ContractRules.Filled(failures, "new_due_date", command.NewDueDate, Presence.Required);
            if (command.NewDueDate.Value is { } due && due <= today)
            {
                ContractRules.Add(failures, "new_due_date", "The new due date field must be a date after today.");
            }

            ContractRules.Text(failures, "new_effect_number", command.NewEffectNumber, Presence.Optional, PortfolioEffect.NumberMaxLength);
            ContractRules.Amount(failures, "interest_rate_percentage", command.InterestRatePercentage, Presence.Optional, 0m, 100m);
            ClmValidation.Whole(failures, "deferral_days", command.DeferralDays, Presence.Optional, 0, MaxDays);
            ContractRules.Amount(failures, "partial_payment_amount", command.PartialPaymentAmount, Presence.Optional, 0m, MaxAmount);
            ContractRules.Amount(failures, "stamp_duty_declared", command.StampDutyDeclared, Presence.Optional, 0m, MaxStamp);
            if (command.RenewedAt.Value is { } renewed && renewed > today)
            {
                ContractRules.Add(failures, "renewed_at", "The renewed at field must be a date before or equal to today.");
            }

            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
        this.CheckLookups((command, failures, cancellationToken) =>
            EffectDetailRules.CheckBankAccountAsync(failures, command.BankAccountId, bankAccounts, cancellationToken));
    }
}
