// <copyright file="CloseContractRoundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Validates <see cref="CloseContractRoundCommand"/> (Laravel "CloseRoundRequest").
/// </summary>
public sealed class CloseContractRoundCommandValidator : AbstractValidator<CloseContractRoundCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloseContractRoundCommandValidator"/> class.
    /// </summary>
    public CloseContractRoundCommandValidator()
    {
        _ = RuleFor(c => c.Outcome).NotEmpty().Must(outcome => ContractRoundOutcomes.All.Contains(outcome, StringComparer.Ordinal)).WithMessage("The selected outcome is invalid.");
        _ = RuleFor(c => c.Summary).MaximumLength(ContractNegotiationRound.SummaryMaxLength);
    }
}
