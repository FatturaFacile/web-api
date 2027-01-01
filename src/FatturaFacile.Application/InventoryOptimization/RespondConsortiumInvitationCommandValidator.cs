// <copyright file="RespondConsortiumInvitationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The respond consortium invitation command validator.</summary>
public sealed class RespondConsortiumInvitationCommandValidator : AbstractValidator<RespondConsortiumInvitationCommand>
{
    /// <summary>Initializes a new instance.</summary>
    public RespondConsortiumInvitationCommandValidator() =>
        _ = RuleFor(c => c.Decision)
            .NotEmpty()
            .Must(d => d is null or OptimizationVocabulary.Accept or OptimizationVocabulary.Decline or OptimizationVocabulary.Withdraw)
            .WithMessage("The selected decision is invalid.");
}
