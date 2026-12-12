// <copyright file="CreateRibaBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Validates <see cref="CreateRibaBatchCommand"/>, worded like the Laravel "RibaController::store" rules.
/// </summary>
public sealed partial class CreateRibaBatchCommandValidator : AbstractValidator<CreateRibaBatchCommand>
{
    /// <summary>The longest batch reference.</summary>
    public const int ReferenceMaxLength = 20;

    /// <summary>The largest amount a receipt record holds (thirteen digits of cents).</summary>
    public const decimal MaxAmount = 99_999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRibaBatchCommandValidator"/> class.
    /// </summary>
    /// <param name="bankAccounts">The bank accounts.</param>
    /// <param name="invoices">The customer invoices.</param>
    public CreateRibaBatchCommandValidator(IRepository<BankAccount> bankAccounts, IRepository<Invoice> invoices)
    {
        ArgumentNullException.ThrowIfNull(bankAccounts);
        ArgumentNullException.ThrowIfNull(invoices);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            CheckSia(failures, command.SiaCode);
            ContractRules.Text(failures, "batch_reference", command.BatchReference, Presence.Optional, ReferenceMaxLength);
            CheckReceipts(failures, command.Receipts);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BankAccountId.Value is { } bankAccountId && !await bankAccounts.AnyAsync(a => a.Id == bankAccountId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_account_id", $"The selected {ContractRules.Label("bank_account_id")} is invalid.");
            }

            await CheckInvoicesAsync(invoices, command.Receipts.Value, failures, cancellationToken).ConfigureAwait(false);
        });
    }

    [GeneratedRegex("^[0-9A-Za-z]{5}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SiaPattern { get; }

    [GeneratedRegex(@"^\d{5}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BankCodePattern { get; }

    private static void CheckSia(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        if (value.Value is null)
        {
            ContractRules.Add(failures, "sia_code", "The sia code field is required.");
        }
        else if (!SiaPattern.IsMatch(value.Value))
        {
            ContractRules.Add(failures, "sia_code", "The sia code field format is invalid.");
        }
    }

    private static void CheckReceipts(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<RibaReceiptInput>?> value)
    {
        if (value.Value is not { } receipts)
        {
            ContractRules.Add(failures, "receipts", "The receipts field is required.");
            return;
        }

        if (receipts.Count == 0)
        {
            ContractRules.Add(failures, "receipts", "The receipts field must have at least 1 items.");
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < receipts.Count; index++)
        {
            CheckReceipt(failures, "receipts." + index.ToString(CultureInfo.InvariantCulture) + ".", receipts[index], seen);
        }
    }

    private static void CheckReceipt(ICollection<ValidationFailure> failures, string prefix, RibaReceiptInput receipt, HashSet<Guid> seen)
    {
        if (receipt.InvoiceId is not { } invoiceId)
        {
            ContractRules.Add(failures, prefix + "invoice_id", $"The {ContractRules.Label(prefix + "invoice_id")} field is required.");
        }
        else if (!seen.Add(invoiceId))
        {
            ContractRules.Add(failures, prefix + "invoice_id", $"The {ContractRules.Label(prefix + "invoice_id")} field has a duplicate value.");
        }

        _ = ContractRules.Filled(failures, prefix + "due_date", new Optional<DateOnly?>(receipt.DueDate), Presence.Required);
        ContractRules.Amount(failures, prefix + "amount", new Optional<decimal?>(receipt.Amount), Presence.Optional, 0m, MaxAmount, minExclusive: true);
        CheckBankCode(failures, prefix + "debtor_abi", receipt.DebtorAbi);
        CheckBankCode(failures, prefix + "debtor_cab", receipt.DebtorCab);
    }

    private static void CheckBankCode(ICollection<ValidationFailure> failures, string field, string? code)
    {
        if (code is not null && !BankCodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    private static async Task CheckInvoicesAsync(IRepository<Invoice> invoices, IReadOnlyList<RibaReceiptInput>? receipts, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        if (receipts is null)
        {
            return;
        }

        var ids = receipts.Where(r => r.InvoiceId is not null).Select(r => r.InvoiceId!.Value).Distinct().ToList();
        var known = (await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        for (var index = 0; index < receipts.Count; index++)
        {
            if (receipts[index].InvoiceId is { } id && !known.Contains(id))
            {
                var field = "receipts." + index.ToString(CultureInfo.InvariantCulture) + ".invoice_id";
                ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
            }
        }
    }
}
