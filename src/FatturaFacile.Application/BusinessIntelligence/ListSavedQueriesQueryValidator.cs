// <copyright file="ListSavedQueriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the filters of the saved query list.</summary>
public sealed class ListSavedQueriesQueryValidator : AbstractValidator<ListSavedQueriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSavedQueriesQueryValidator"/> class.</summary>
    public ListSavedQueriesQueryValidator()
    {
        _ = RuleFor(q => q.Dataset).MaximumLength(40).OverridePropertyName("dataset");
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
    }
}
