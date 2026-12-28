// <copyright file="ListCuRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="ListCuRecordsQuery"/>.</summary>
public sealed class ListCuRecordsQueryValidator : AbstractValidator<ListCuRecordsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCuRecordsQueryValidator"/> class.</summary>
    public ListCuRecordsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => RecipientChecks.Year(context, "tax_year", query.TaxYear));
    }
}
