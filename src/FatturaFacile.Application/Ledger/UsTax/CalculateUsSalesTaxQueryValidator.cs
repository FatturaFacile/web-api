// <copyright file="CalculateUsSalesTaxQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="CalculateUsSalesTaxQuery"/> (Laravel "UsTaxController@calculate"): the state (two letters) and the goods
/// amount are required, the amounts are not negative and the county, city and ZIP code have at most 80, 80 and 10 characters.
/// </summary>
public sealed class CalculateUsSalesTaxQueryValidator : AbstractValidator<CalculateUsSalesTaxQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateUsSalesTaxQueryValidator"/> class.
    /// </summary>
    public CalculateUsSalesTaxQueryValidator()
    {
        _ = RuleFor(c => c.State)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The state field is required.")
            .StateCode()
            .OverridePropertyName("state");
        _ = RuleFor(c => c.TaxableAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The taxable amount field is required.")
            .GreaterThanOrEqualTo(0m)
            .WithMessage("The taxable amount field must be at least 0.")
            .OverridePropertyName("taxable_amount");
        _ = RuleFor(c => c.ShippingAmount)
            .GreaterThanOrEqualTo(0m)
            .When(c => c.ShippingAmount is not null)
            .WithMessage("The shipping amount field must be at least 0.")
            .OverridePropertyName("shipping_amount");
        _ = RuleFor(c => c.County).AtMost(80, "county").OverridePropertyName("county");
        _ = RuleFor(c => c.City).AtMost(80, "city").OverridePropertyName("city");
        _ = RuleFor(c => c.Zip).AtMost(10, "zip").OverridePropertyName("zip");
    }
}
