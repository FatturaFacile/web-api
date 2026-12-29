// <copyright file="GetFundBalancesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Validates <see cref="GetFundBalancesQuery"/>.</summary>
public sealed class GetFundBalancesQueryValidator : AbstractValidator<GetFundBalancesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetFundBalancesQueryValidator"/> class.</summary>
    public GetFundBalancesQueryValidator()
    {
        _ = RuleFor(x => x.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
    }
}
