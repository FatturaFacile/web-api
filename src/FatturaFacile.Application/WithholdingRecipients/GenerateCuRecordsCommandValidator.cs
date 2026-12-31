// <copyright file="GenerateCuRecordsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="GenerateCuRecordsCommand"/>.</summary>
public sealed class GenerateCuRecordsCommandValidator : AbstractValidator<GenerateCuRecordsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateCuRecordsCommandValidator"/> class.</summary>
    public GenerateCuRecordsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            RecipientChecks.Required(context, "tax_year", command.TaxYear is null);
            RecipientChecks.Year(context, "tax_year", command.TaxYear);
        });
    }
}
