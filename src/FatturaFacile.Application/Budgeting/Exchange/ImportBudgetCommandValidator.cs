// <copyright file="ImportBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Validates the upload.</summary>
public sealed class ImportBudgetCommandValidator : AbstractValidator<ImportBudgetCommand>
{
    private static readonly string[] Flags = ["0", "1", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="ImportBudgetCommandValidator"/> class.</summary>
    public ImportBudgetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Content is not { Length: > 0 } content)
            {
                ContractRules.Add(failures, "file", "The file field is required.");
            }
            else if (content.Length > BudgetImportFile.MaxBytes)
            {
                ContractRules.Add(failures, "file", "The file field must not be greater than 10240 kilobytes.");
            }
            else if (command.Format is null)
            {
                ContractRules.Add(failures, "file", "The file must be an .xlsx or .csv file.");
            }

            if (!string.IsNullOrEmpty(command.Mode) && !BudgetImportModes.All.Contains(command.Mode, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "mode", "The selected mode is invalid.");
            }

            if (!string.IsNullOrEmpty(command.ValidateOnly) && !Flags.Contains(command.ValidateOnly, StringComparer.OrdinalIgnoreCase))
            {
                ContractRules.Add(failures, "validate_only", "The validate only field must be true or false.");
            }
        });
    }
}
