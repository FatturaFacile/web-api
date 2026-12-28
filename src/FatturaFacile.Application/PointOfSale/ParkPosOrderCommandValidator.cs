// <copyright file="ParkPosOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="ParkPosOrderCommand"/>.</summary>
public sealed class ParkPosOrderCommandValidator : AbstractValidator<ParkPosOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ParkPosOrderCommandValidator"/> class.</summary>
    public ParkPosOrderCommandValidator()
    {
        Include(new PosOrderInputValidator(paymentsRequired: false));
    }
}
