// <copyright file="ExportWipValuationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.IndustrialCosting;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Validates <see cref="ExportWipValuationCommand"/>.</summary>
public sealed class ExportWipValuationCommandValidator : AbstractValidator<ExportWipValuationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExportWipValuationCommandValidator"/> class.</summary>
    public ExportWipValuationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.FiscalYear is null)
            {
                ContractRules.Add(failures, "fiscal_year", "The fiscal year field is required.");
            }

            if (command.Month is null)
            {
                ContractRules.Add(failures, "period_month", "The period month field is required.");
            }

            if (command.Standard is null || !AccountingStandards.All.Contains(command.Standard, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "accounting_standard", "The selected accounting standard is invalid.");
            }

            if (!WipValuationExporter.Formats.Contains(command.Format, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "format", "The selected format is invalid.");
            }
        });
    }
}
