// <copyright file="ExportCuRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="ExportCuRecordsQuery"/>.</summary>
public sealed class ExportCuRecordsQueryValidator : AbstractValidator<ExportCuRecordsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportCuRecordsQueryValidator"/> class.</summary>
    public ExportCuRecordsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            RecipientChecks.Required(context, "tax_year", query.TaxYear is null);
            RecipientChecks.Year(context, "tax_year", query.TaxYear);
        });
    }
}
