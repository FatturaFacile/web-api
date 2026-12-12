// <copyright file="CloseCashRegisterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Validates <see cref="CloseCashRegisterCommand"/>, worded like the Laravel "CloseCashRegisterRequest".
/// </summary>
public sealed class CloseCashRegisterCommandValidator : AbstractValidator<CloseCashRegisterCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloseCashRegisterCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public CloseCashRegisterCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "closing_date", command.ClosingDate, Presence.Required);
            TreasuryRules.NotAfter(failures, "closing_date", command.ClosingDate, DateOnly.FromDateTime(clock.UtcNow));
            ContractRules.Amount(failures, "counted_balance", command.CountedBalance, Presence.Required, 0m, TreasuryRules.MaxAmount);
            TreasuryRules.TwoDecimals(failures, "counted_balance", command.CountedBalance);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, CashClosing.NotesMaxLength);
        });
    }
}
