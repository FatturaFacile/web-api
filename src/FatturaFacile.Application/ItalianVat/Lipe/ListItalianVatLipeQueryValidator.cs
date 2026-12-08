// <copyright file="ListItalianVatLipeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Rules of the LIPE list filters.
/// </summary>
public sealed class ListItalianVatLipeQueryValidator : AbstractValidator<ListItalianVatLipeQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListItalianVatLipeQueryValidator"/> class.
    /// </summary>
    public ListItalianVatLipeQueryValidator()
    {
        _ = RuleFor(q => q.Year)
                .InclusiveBetween(ItalianVatLipeIdentifierValidator.FirstYear, ItalianVatLipeIdentifierValidator.LastYear)
                .WithMessage("The year field must be between 2017 and 2100.")
                .OverridePropertyName("year");
    }
}
