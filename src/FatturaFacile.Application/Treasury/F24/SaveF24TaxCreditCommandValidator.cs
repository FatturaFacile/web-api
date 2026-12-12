// <copyright file="SaveF24TaxCreditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="SaveF24TaxCreditCommand"/>.</summary>
public sealed class SaveF24TaxCreditCommandValidator : AbstractValidator<SaveF24TaxCreditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveF24TaxCreditCommandValidator"/> class.</summary>
    public SaveF24TaxCreditCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "tax_code", command.TaxCode, Presence.Required, 12);
            ContractRules.Text(failures, "reference_year", command.ReferenceYear, Presence.Required, 4);
            if (command.ReferenceYear.Value is { } year && !IsYear(year))
            {
                ContractRules.Add(failures, "reference_year", "The reference year field format is invalid.");
            }

            ContractRules.Amount(failures, "available_amount", command.AvailableAmount, Presence.Required, 0m, TreasuryRules.MaxAmount);
            ContractRules.Text(failures, "origin", command.Origin, Presence.Optional, 120);
        });
    }

    private static bool IsYear(string value) =>
        value.Length == 4 && value.All(char.IsAsciiDigit) && (value.StartsWith("19", StringComparison.Ordinal) || value.StartsWith("20", StringComparison.Ordinal));
}
