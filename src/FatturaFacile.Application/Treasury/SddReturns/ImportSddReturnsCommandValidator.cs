// <copyright file="ImportSddReturnsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddReturns;

/// <summary>Validates the import of a report.</summary>
public sealed class ImportSddReturnsCommandValidator : AbstractValidator<ImportSddReturnsCommand>
{
    private const decimal MaxFee = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="ImportSddReturnsCommandValidator"/> class.</summary>
    public ImportSddReturnsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.File is null)
            {
                ContractRules.Add(failures, "file", "The file field is required.");
            }
            else
            {
                TreasuryUploadRules.Check(failures, "file", command.File, "xml", "txt");
            }

            if (command.BankFee is < 0m or > MaxFee)
            {
                ContractRules.Add(failures, "bank_fee", "The bank fee must be between 0 and 9999999999999.99.");
            }
        });
    }
}
