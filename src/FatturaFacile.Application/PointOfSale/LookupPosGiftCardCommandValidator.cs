// <copyright file="LookupPosGiftCardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="LookupPosGiftCardCommand"/>.</summary>
public sealed class LookupPosGiftCardCommandValidator : AbstractValidator<LookupPosGiftCardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LookupPosGiftCardCommandValidator"/> class.</summary>
    public LookupPosGiftCardCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(64).OverridePropertyName("code");
    }
}
