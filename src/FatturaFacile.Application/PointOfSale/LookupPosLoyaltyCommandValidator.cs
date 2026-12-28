// <copyright file="LookupPosLoyaltyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="LookupPosLoyaltyCommand"/>.</summary>
public sealed class LookupPosLoyaltyCommandValidator : AbstractValidator<LookupPosLoyaltyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LookupPosLoyaltyCommandValidator"/> class.</summary>
    public LookupPosLoyaltyCommandValidator()
    {
        _ = RuleFor(c => c.CustomerId).NotEmpty().OverridePropertyName("customer_id");
    }
}
