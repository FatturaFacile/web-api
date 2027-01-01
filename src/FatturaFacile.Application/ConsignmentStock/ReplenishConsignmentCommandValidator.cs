// <copyright file="ReplenishConsignmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ReplenishConsignmentCommand"/>.
/// </summary>
public sealed class ReplenishConsignmentCommandValidator : AbstractValidator<ReplenishConsignmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReplenishConsignmentCommandValidator"/> class.
    /// </summary>
    public ReplenishConsignmentCommandValidator()
    {
        _ = RuleFor(c => c.Lines).NotEmpty().OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).SetValidator(new DispatchLineValidator()).OverridePropertyName("lines");
    }
}
