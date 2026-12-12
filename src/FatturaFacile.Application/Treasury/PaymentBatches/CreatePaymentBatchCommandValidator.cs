// <copyright file="CreatePaymentBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="CreatePaymentBatchCommand"/>, worded like the Laravel "StorePaymentBatchRequest".
/// </summary>
public sealed class CreatePaymentBatchCommandValidator : AbstractValidator<CreatePaymentBatchCommand>
{
    private const int IbanMaxLength = 42;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePaymentBatchCommandValidator"/> class.
    /// </summary>
    public CreatePaymentBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            ContractRules.Text(failures, "batch_reference", command.BatchReference, Presence.Optional, PaymentBatch.ReferenceMaxLength);
            ContractRules.OneOf(failures, "payment_method", command.PaymentMethod, Presence.Optional, PaymentBatchMethods.All);
            _ = ContractRules.Filled(failures, "execution_date", command.ExecutionDate, Presence.Optional);
            if (command.Currency.Value is not null)
            {
                TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            }

            CheckLines(failures, command.Lines);
        });
    }

    private static void CheckLines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<PaymentLineInput>?> value)
    {
        if (value.Value is not { } lines)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(failures, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", lines[index]);
        }
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string prefix, PaymentLineInput line)
    {
        ContractRules.Text(failures, prefix + "recipient_name", Sent(line.RecipientName), Presence.Required, PaymentLine.RecipientNameMaxLength);
        CheckIban(failures, prefix + "recipient_iban", line.RecipientIban);
        ContractRules.Text(failures, prefix + "recipient_bic", Sent(line.RecipientBic), Presence.Optional, 11);
        ContractRules.Amount(failures, prefix + "amount", new Optional<decimal?>(line.Amount), Presence.Required, 0m, max: null, minExclusive: true);
        if (line.Currency is not null)
        {
            TreasuryRules.CurrencyCode(failures, prefix + "currency", Sent(line.Currency));
        }

        ContractRules.Text(failures, prefix + "remittance_reference", Sent(line.RemittanceReference), Presence.Optional, PaymentLine.RemittanceMaxLength);
    }

    private static void CheckIban(ICollection<ValidationFailure> failures, string field, string? iban)
    {
        ContractRules.Text(failures, field, Sent(iban), Presence.Required, IbanMaxLength);
        if (!string.IsNullOrEmpty(iban) && iban.Length <= IbanMaxLength && !IbanChecks.IsChecksumValid(IbanChecks.Normalize(iban)))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} must be a valid IBAN.");
        }
    }

    private static Optional<string?> Sent(string? value) => new(value);
}
