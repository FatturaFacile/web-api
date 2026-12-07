// <copyright file="LookupUsSalesTaxQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="LookupUsSalesTaxQuery"/> (Laravel "UsTaxController@lookup"): the state (two letters) is required without a
/// ZIP code and the ZIP code without a state; the county, city and ZIP code have at most 80, 80 and 10 characters.
/// </summary>
public sealed class LookupUsSalesTaxQueryValidator : AbstractValidator<LookupUsSalesTaxQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LookupUsSalesTaxQueryValidator"/> class.
    /// </summary>
    public LookupUsSalesTaxQueryValidator()
    {
        _ = RuleFor(c => c.State)
            .NotEmpty()
            .When(c => string.IsNullOrWhiteSpace(c.Zip))
            .WithMessage("The state field is required when zip is not present.")
            .OverridePropertyName("state");
        _ = RuleFor(c => c.State)
            .StateCode()
            .When(c => !string.IsNullOrWhiteSpace(c.State))
            .OverridePropertyName("state");
        _ = RuleFor(c => c.Zip)
            .NotEmpty()
            .When(c => string.IsNullOrWhiteSpace(c.State))
            .WithMessage("The zip field is required when state is not present.")
            .OverridePropertyName("zip");
        _ = RuleFor(c => c.Zip).AtMost(10, "zip").OverridePropertyName("zip");
        _ = RuleFor(c => c.County).AtMost(80, "county").OverridePropertyName("county");
        _ = RuleFor(c => c.City).AtMost(80, "city").OverridePropertyName("city");
    }
}
