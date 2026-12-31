// <copyright file="CompletePosOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="CompletePosOrderCommand"/>.</summary>
public sealed class CompletePosOrderCommandValidator : AbstractValidator<CompletePosOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompletePosOrderCommandValidator"/> class.</summary>
    public CompletePosOrderCommandValidator()
    {
        Include(new PosOrderInputValidator(paymentsRequired: true));
    }
}
