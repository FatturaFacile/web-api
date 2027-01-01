// <copyright file="RespondConsortiumInvitationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The respond consortium invitation command validator.</summary>
public sealed class RespondConsortiumInvitationCommandValidator : AbstractValidator<RespondConsortiumInvitationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RespondConsortiumInvitationCommandValidator"/> class.</summary>
    public RespondConsortiumInvitationCommandValidator()
    {
        _ = RuleFor(c => c.Decision)
            .NotEmpty()
            .Must(d => d is null || new[] { OptimizationVocabulary.Accept, OptimizationVocabulary.Decline, OptimizationVocabulary.Withdraw }.Contains(d, StringComparer.Ordinal))
            .WithMessage("The selected decision is invalid.");
    }
}
