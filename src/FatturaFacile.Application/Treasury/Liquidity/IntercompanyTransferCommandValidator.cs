// <copyright file="IntercompanyTransferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Validates <see cref="IntercompanyTransferCommand"/>, worded like the Laravel "IntercompanyTransferRequest".
/// </summary>
public sealed class IntercompanyTransferCommandValidator : AbstractValidator<IntercompanyTransferCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyTransferCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="pools">The cash pools.</param>
    public IntercompanyTransferCommandValidator(IRepository<BankAccount> bankAccounts, IRepository<CashPool> pools)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(pools);
        this.Check((command, failures) =>
        {
            var hasSource = ContractRules.Filled(failures, "source_bank_account_id", command.SourceBankAccountId, Presence.Required);
            var hasDestination = ContractRules.Filled(failures, "destination_bank_account_id", command.DestinationBankAccountId, Presence.Required);
            if (hasSource && hasDestination && command.SourceBankAccountId.Value == command.DestinationBankAccountId.Value)
            {
                ContractRules.Add(failures, "destination_bank_account_id", "The destination bank account id field and source bank account id must be different.");
            }

            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0m, max: null, minExclusive: true);
            TreasuryRules.MaxDecimals(failures, "amount", command.Amount, 2);
            _ = ContractRules.Filled(failures, "transfer_date", command.TransferDate, Presence.Optional);
            ContractRules.Amount(failures, "intercompany_interest_rate", command.IntercompanyInterestRate, Presence.Optional, 0m, 1m);
            _ = ContractRules.Filled(failures, "cash_pool_id", command.CashPoolId, Presence.Optional);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            foreach (var (field, id) in new[] { ("source_bank_account_id", command.SourceBankAccountId.Value), ("destination_bank_account_id", command.DestinationBankAccountId.Value) })
            {
                if (id is { } accountId && !await bankAccounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
                }
            }

            if (command.CashPoolId.Value is { } poolId && !await pools.AnyAsync(p => p.Id == poolId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "cash_pool_id", $"The selected {ContractRules.Label("cash_pool_id")} is invalid.");
            }
        });
    }
}
