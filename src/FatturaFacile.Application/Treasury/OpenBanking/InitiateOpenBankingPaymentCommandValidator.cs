// <copyright file="InitiateOpenBankingPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Validates <see cref="InitiateOpenBankingPaymentCommand"/>, worded like the Laravel "InitiateOpenBankingPaymentRequest".</summary>
public sealed class InitiateOpenBankingPaymentCommandValidator : AbstractValidator<InitiateOpenBankingPaymentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InitiateOpenBankingPaymentCommandValidator"/> class.</summary>
    public InitiateOpenBankingPaymentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "consent_id", command.ConsentId, Presence.Required);
            ContractRules.Text(failures, "creditor_iban", command.CreditorIban, Presence.Required, 42);
            if (!string.IsNullOrEmpty(command.CreditorIban.Value) && !IbanChecks.IsChecksumValid(IbanChecks.Normalize(command.CreditorIban.Value)))
            {
                ContractRules.Add(failures, "creditor_iban", "The creditor iban must be a valid IBAN.");
            }

            ContractRules.Text(failures, "creditor_name", command.CreditorName, Presence.Required, OpenBankingPayment.TextMaxLength);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, 0m, max: 999_999_999.99m, minExclusive: true);
            TreasuryRules.TwoDecimals(failures, "amount", command.Amount);
            if (string.IsNullOrEmpty(command.Currency.Value))
            {
                ContractRules.Add(failures, "currency", "The currency field is required.");
            }
            else
            {
                TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            }

            ContractRules.Text(failures, "remittance_information", command.RemittanceInformation, Presence.Optional, OpenBankingPayment.TextMaxLength);
        });
    }
}
