// <copyright file="CreateOpenBankingConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Validates <see cref="CreateOpenBankingConsentCommand"/>.</summary>
public sealed class CreateOpenBankingConsentCommandValidator : AbstractValidator<CreateOpenBankingConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOpenBankingConsentCommandValidator"/> class.</summary>
    public CreateOpenBankingConsentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "iban", command.Iban, Presence.Required, 42);
            if (!string.IsNullOrEmpty(command.Iban.Value) && !IbanChecks.IsChecksumValid(IbanChecks.Normalize(command.Iban.Value)))
            {
                ContractRules.Add(failures, "iban", "The iban must be a valid IBAN.");
            }
        });
    }
}
