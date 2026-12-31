// <copyright file="ListDashboardsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a dashboard search.</summary>
public sealed class ListDashboardsQueryValidator : AbstractValidator<ListDashboardsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDashboardsQueryValidator"/> class.</summary>
    public ListDashboardsQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
    }
}
