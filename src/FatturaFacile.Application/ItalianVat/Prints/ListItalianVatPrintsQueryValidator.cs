// <copyright file="ListItalianVatPrintsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Validates <see cref="ListItalianVatPrintsQuery"/> (Laravel "PrintListRequest").
/// </summary>
public sealed class ListItalianVatPrintsQueryValidator : AbstractValidator<ListItalianVatPrintsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListItalianVatPrintsQueryValidator"/> class.
    /// </summary>
    public ListItalianVatPrintsQueryValidator()
    {
        _ = RuleFor(q => q.Year).InclusiveBetween(2000, 2100).WithMessage("The year field must be between 2000 and 2100.").OverridePropertyName("year");
    }
}
