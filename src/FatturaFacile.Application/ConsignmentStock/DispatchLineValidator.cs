// <copyright file="DispatchLineValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="DispatchLineInput"/>.
/// </summary>
public sealed class DispatchLineValidator : AbstractValidator<DispatchLineInput>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DispatchLineValidator"/> class.
    /// </summary>
    public DispatchLineValidator()
    {
        _ = RuleFor(l => l.ProductId).NotNull();
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m);
        _ = RuleFor(l => l.BatchOrSerialNumber).MaximumLength(80);
        _ = RuleFor(l => l.UnitPrice).GreaterThanOrEqualTo(0m);
        _ = RuleFor(l => l.TaxRate).InclusiveBetween(0m, 100m);
    }
}
