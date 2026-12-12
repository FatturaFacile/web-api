// <copyright file="CreatePagoPaNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Validates <see cref="CreatePagoPaNoticeCommand"/>, worded like the Laravel "StorePagoPaNoticeRequest".
/// </summary>
public sealed class CreatePagoPaNoticeCommandValidator : AbstractValidator<CreatePagoPaNoticeCommand>
{
    /// <summary>The only currency pagoPA accepts.</summary>
    public const string Currency = "EUR";

    private static readonly string[] AcceptedCurrencies = [Currency];

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePagoPaNoticeCommandValidator"/> class.
    /// </summary>
    public CreatePagoPaNoticeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "invoice_id", command.InvoiceId, Presence.Optional);
            CheckReference(failures, command);
            ContractRules.Text(failures, "debtor_name", command.DebtorName, Presence.Required, PagoPaPaymentNotice.DebtorNameMaxLength);
            CheckDebtorFiscalCode(failures, command.DebtorFiscalCode);
            TreasuryRules.MovementAmount(failures, "amount", command.Amount);
            ContractRules.OneOf(failures, "currency", command.Currency, Presence.Optional, AcceptedCurrencies);
            _ = ContractRules.Filled(failures, "due_date", command.DueDate, Presence.Required);
            ContractRules.Text(failures, "causale", command.Causale, Presence.Required, PagoPaPaymentNotice.CausaleMaxLength);
            CheckCreditorFiscalCode(failures, command.CreditorFiscalCode);
        });
    }

    private static void CheckReference(ICollection<ValidationFailure> failures, CreatePagoPaNoticeCommand command)
    {
        ContractRules.Text(failures, "reference_type", command.ReferenceType, Presence.Optional, PagoPaPaymentNotice.ReferenceTypeMaxLength);
        _ = ContractRules.Filled(failures, "reference_id", command.ReferenceId, Presence.Optional);
        var hasType = !string.IsNullOrEmpty(command.ReferenceType.Value);
        var hasId = command.ReferenceId.Value is not null;
        if (hasId && !hasType)
        {
            ContractRules.Add(failures, "reference_type", "The reference type field is required when reference id is present.");
        }

        if (hasType && !hasId)
        {
            ContractRules.Add(failures, "reference_id", "The reference id field is required when reference type is present.");
        }
    }

    private static void CheckDebtorFiscalCode(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        if (string.IsNullOrEmpty(value.Value))
        {
            return;
        }

        var code = value.Value;
        if (!PagoPaPatterns.IsAlphanumeric(code))
        {
            ContractRules.Add(failures, "debtor_fiscal_code", "The debtor fiscal code field must only contain letters and numbers.");
        }
        else if (code.Length < PagoPaPaymentNotice.DebtorFiscalCodeMinLength)
        {
            ContractRules.Add(failures, "debtor_fiscal_code", $"The debtor fiscal code field must be at least {PagoPaPaymentNotice.DebtorFiscalCodeMinLength} characters.");
        }
        else if (code.Length > PagoPaPaymentNotice.DebtorFiscalCodeMaxLength)
        {
            ContractRules.Add(failures, "debtor_fiscal_code", $"The debtor fiscal code field must not be greater than {PagoPaPaymentNotice.DebtorFiscalCodeMaxLength} characters.");
        }
    }

    private static void CheckCreditorFiscalCode(ICollection<ValidationFailure> failures, Optional<string?> value)
    {
        ContractRules.Text(failures, "creditor_fiscal_code", value, Presence.Required, int.MaxValue);
        if (value.Value is not { Length: > 0 } code)
        {
            return;
        }

        if (!PagoPaPatterns.IsElevenDigits(code))
        {
            ContractRules.Add(failures, "creditor_fiscal_code", "The creditor fiscal code field format is invalid.");
        }
    }
}
