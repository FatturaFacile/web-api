// <copyright file="OpenContractRoundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Validates <see cref="OpenContractRoundCommand"/> (Laravel "OpenRoundRequest").
/// </summary>
public sealed class OpenContractRoundCommandValidator : AbstractValidator<OpenContractRoundCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OpenContractRoundCommandValidator"/> class.
    /// </summary>
    public OpenContractRoundCommandValidator()
    {
        _ = RuleFor(c => c.Summary).MaximumLength(ContractNegotiationRound.SummaryMaxLength);
    }
}
