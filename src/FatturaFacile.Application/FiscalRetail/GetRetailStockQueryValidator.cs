// <copyright file="GetRetailStockQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="GetRetailStockQuery"/>.</summary>
public sealed class GetRetailStockQueryValidator : AbstractValidator<GetRetailStockQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRetailStockQueryValidator"/> class.</summary>
    public GetRetailStockQueryValidator()
    {
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 500).OverridePropertyName("limit");
    }
}
