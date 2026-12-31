// <copyright file="ListCalculatedMeasuresQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the filter of the calculated measure list.</summary>
public sealed class ListCalculatedMeasuresQueryValidator : AbstractValidator<ListCalculatedMeasuresQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCalculatedMeasuresQueryValidator"/> class.</summary>
    public ListCalculatedMeasuresQueryValidator()
    {
        _ = RuleFor(q => q.Dataset).MaximumLength(40).OverridePropertyName("dataset");
    }
}
