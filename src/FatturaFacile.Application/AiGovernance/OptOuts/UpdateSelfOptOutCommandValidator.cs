// <copyright file="UpdateSelfOptOutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Validates <see cref="UpdateSelfOptOutCommand"/>.
/// </summary>
public sealed class UpdateSelfOptOutCommandValidator : AbstractValidator<UpdateSelfOptOutCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateSelfOptOutCommandValidator"/> class.</summary>
    public UpdateSelfOptOutCommandValidator()
    {
        _ = RuleFor(c => c.OptedOut)
            .NotNull()
            .WithMessage("The opted out field is required.")
            .OverridePropertyName("opted_out");
        _ = RuleFor(c => c.Reason)
            .MaximumLength(AiOptOut.ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 500 characters.");
    }
}
