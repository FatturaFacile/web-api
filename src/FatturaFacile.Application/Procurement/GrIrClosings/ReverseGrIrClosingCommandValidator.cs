// <copyright file="ReverseGrIrClosingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Validates the reversal of a GR/IR closing (Laravel "ReverseGrIrClosingRequest").
/// </summary>
public sealed class ReverseGrIrClosingCommandValidator : AbstractValidator<ReverseGrIrClosingCommand>
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseGrIrClosingCommandValidator"/> class.
    /// </summary>
    public ReverseGrIrClosingCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
    }
}
