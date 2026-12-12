// <copyright file="PostCashMovementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Validates <see cref="PostCashMovementCommand"/>, worded like the Laravel "StoreCashMovementRequest".
/// </summary>
public sealed class PostCashMovementCommandValidator : AbstractValidator<PostCashMovementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PostCashMovementCommandValidator"/> class.
    /// </summary>
    /// <param name="ledgerAccounts">The ledger accounts.</param>
    /// <param name="clock">The clock.</param>
    public PostCashMovementCommandValidator(IRepository<LedgerAccount> ledgerAccounts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(ledgerAccounts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "movement_date", command.MovementDate, Presence.Required);
            TreasuryRules.NotAfter(failures, "movement_date", command.MovementDate, DateOnly.FromDateTime(clock.UtcNow));
            ContractRules.OneOf(failures, "direction", command.Direction, Presence.Required, CashMovementDirections.All);
            ContractRules.OneOf(failures, "payment_method", command.PaymentMethod, Presence.Optional, CashPaymentMethods.All);
            TreasuryRules.MovementAmount(failures, "amount", command.Amount);
            _ = ContractRules.Filled(failures, "counter_account_id", command.CounterAccountId, Presence.Required);
            ContractRules.Text(failures, "description", command.Description, Presence.Required, CashMovement.DescriptionMaxLength);
            ContractRules.Text(failures, "reference", command.Reference, Presence.Optional, CashMovement.ReferenceMaxLength);
            ContractRules.Text(failures, "idempotency_key", command.IdempotencyKey, Presence.Required, CashMovement.IdempotencyKeyMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.CounterAccountId.Value is { } accountId && !await ledgerAccounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "counter_account_id", "The selected counter account id is invalid.");
            }
        });
    }
}
