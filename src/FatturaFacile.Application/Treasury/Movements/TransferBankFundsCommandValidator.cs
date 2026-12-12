// <copyright file="TransferBankFundsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Validates <see cref="TransferBankFundsCommand"/>, worded like the Laravel "StoreTransferRequest".
/// </summary>
public sealed class TransferBankFundsCommandValidator : AbstractValidator<TransferBankFundsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TransferBankFundsCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    public TransferBankFundsCommandValidator(IRepository<BankAccount> bankAccounts)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        this.Check((command, failures) =>
        {
            var hasFrom = ContractRules.Filled(failures, "from_bank_account_id", command.FromBankAccountId, Presence.Required);
            var hasTo = ContractRules.Filled(failures, "to_bank_account_id", command.ToBankAccountId, Presence.Required);
            if (hasFrom && hasTo && command.FromBankAccountId.Value == command.ToBankAccountId.Value)
            {
                ContractRules.Add(failures, "to_bank_account_id", "The to bank account id field and from bank account id must be different.");
            }

            TreasuryRules.MovementAmount(failures, "amount", command.Amount);
            _ = ContractRules.Filled(failures, "transfer_date", command.TransferDate, Presence.Required);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, TreasuryBankMovement.DescriptionMaxLength);
            ContractRules.Text(failures, "idempotency_key", command.IdempotencyKey, Presence.Required, TreasuryBankMovement.IdempotencyKeyMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            foreach (var (field, id) in new[] { ("from_bank_account_id", command.FromBankAccountId.Value), ("to_bank_account_id", command.ToBankAccountId.Value) })
            {
                if (id is { } bankAccountId && !await bankAccounts.AnyAsync(a => a.Id == bankAccountId, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
                }
            }
        });
    }
}
