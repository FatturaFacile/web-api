// <copyright file="GetRetailCatalogQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="GetRetailCatalogQuery"/>.</summary>
public sealed class GetRetailCatalogQueryValidator : AbstractValidator<GetRetailCatalogQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRetailCatalogQueryValidator"/> class.</summary>
    public GetRetailCatalogQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(120).OverridePropertyName("search");
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 500).OverridePropertyName("limit");
    }
}
