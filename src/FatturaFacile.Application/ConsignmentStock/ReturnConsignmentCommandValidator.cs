// <copyright file="ReturnConsignmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ReturnConsignmentCommand"/>.
/// </summary>
public sealed class ReturnConsignmentCommandValidator : AbstractValidator<ReturnConsignmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReturnConsignmentCommandValidator"/> class.
    /// </summary>
    public ReturnConsignmentCommandValidator()
    {
        _ = RuleFor(c => c.Lines).NotEmpty().OverridePropertyName("lines");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).OverridePropertyName("notes");
        _ = RuleForEach(c => c.Lines).ChildRules(l => _ = l.RuleFor(x => x.Quantity).NotNull().GreaterThan(0m)).OverridePropertyName("lines");
    }
}
