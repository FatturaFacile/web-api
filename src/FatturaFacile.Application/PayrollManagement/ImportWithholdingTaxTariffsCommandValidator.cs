// <copyright file="ImportWithholdingTaxTariffsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="ImportWithholdingTaxTariffsCommand"/>.</summary>
public sealed class ImportWithholdingTaxTariffsCommandValidator : AbstractValidator<ImportWithholdingTaxTariffsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportWithholdingTaxTariffsCommandValidator"/> class.</summary>
    public ImportWithholdingTaxTariffsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Content))
            {
                context.AddFailure("content", "The content field is required when file is not present.");
            }
            else if (command.Content.Length > ImportWithholdingTaxTariffsCommand.MaximumLength)
            {
                context.AddFailure("file", "The file field must not be greater than 102400 kilobytes.");
            }
        });
    }
}
