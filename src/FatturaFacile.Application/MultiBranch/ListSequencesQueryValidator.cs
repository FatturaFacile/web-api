// <copyright file="ListSequencesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="ListSequencesQuery"/>.</summary>
public sealed class ListSequencesQueryValidator : AbstractValidator<ListSequencesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSequencesQueryValidator"/> class.</summary>
    public ListSequencesQueryValidator()
    {
        _ = RuleFor(q => q.DocumentType).MaximumLength(40).OverridePropertyName("document_type");
        _ = RuleFor(q => q.FiscalYear).InclusiveBetween(2000, 2100).OverridePropertyName("fiscal_year");
    }
}
