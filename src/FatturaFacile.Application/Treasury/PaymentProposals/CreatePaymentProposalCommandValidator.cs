// <copyright file="CreatePaymentProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Validates <see cref="CreatePaymentProposalCommand"/>, worded like the Laravel "StorePaymentProposalRequest".
/// </summary>
public sealed class CreatePaymentProposalCommandValidator : AbstractValidator<CreatePaymentProposalCommand>
{
    /// <summary>The most suppliers a proposal can name.</summary>
    public const int MaxSuppliers = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePaymentProposalCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="contacts">The suppliers.</param>
    /// <param name="clock">The clock.</param>
    public CreatePaymentProposalCommandValidator(IRepository<BankAccount> bankAccounts, IRepository<Contact> contacts, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            _ = ContractRules.Filled(failures, "execution_date", command.ExecutionDate, Presence.Required);
            TreasuryRules.NotBefore(failures, "execution_date", command.ExecutionDate, DateOnly.FromDateTime(clock.UtcNow));
            _ = ContractRules.Filled(failures, "due_until", command.DueUntil, Presence.Required);
            ContractRules.OneOf(failures, "format", command.Format, Presence.Required, PaymentProposalFormats.All);
            CheckSuppliers(failures, command.SupplierIds);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BankAccountId.Value is { } accountId && !await bankAccounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_account_id", "The selected bank account id is invalid.");
            }

            if (command.SupplierIds.Value is { Count: > 0 } supplierIds)
            {
                for (var index = 0; index < supplierIds.Count; index++)
                {
                    if (Guid.TryParse(supplierIds[index], out var supplierId) && !await contacts.AnyAsync(c => c.Id == supplierId, cancellationToken).ConfigureAwait(false))
                    {
                        var key = "supplier_ids." + index.ToString(CultureInfo.InvariantCulture);
                        ContractRules.Add(failures, key, $"The selected {key} is invalid.");
                    }
                }
            }
        });
    }

    private static void CheckSuppliers(ICollection<FluentValidation.Results.ValidationFailure> failures, Optional<IReadOnlyList<string>?> suppliers)
    {
        if (suppliers.Value is not { } ids)
        {
            return;
        }

        if (ids.Count > MaxSuppliers)
        {
            ContractRules.Add(failures, "supplier_ids", $"The supplier ids field must not have more than {MaxSuppliers.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < ids.Count; index++)
        {
            if (!Guid.TryParse(ids[index], out _))
            {
                var key = "supplier_ids." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, key, $"The {key} field must be a valid UUID.");
            }
        }
    }
}
