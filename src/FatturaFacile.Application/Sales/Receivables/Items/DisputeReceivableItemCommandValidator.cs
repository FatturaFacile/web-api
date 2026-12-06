// <copyright file="DisputeReceivableItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the dispute of a receivable item.
/// </summary>
public sealed class DisputeReceivableItemCommandValidator : AbstractValidator<DisputeReceivableItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisputeReceivableItemCommandValidator"/> class.
    /// </summary>
    public DisputeReceivableItemCommandValidator()
    {
        _ = RuleFor(c => c.Disputed.Value)
            .NotNull()
            .WithMessage("The disputed field is required.")
            .OverridePropertyName("disputed");
        _ = RuleFor(c => c.Reason.Value)
            .NotEmpty()
            .WithMessage("The reason field is required when disputed is true.")
            .When(c => c.Disputed.Value == true)
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.Reason.Value)
            .MaximumLength(500)
            .WithMessage("The reason field must not be greater than 500 characters.")
            .OverridePropertyName("reason");
    }
}
