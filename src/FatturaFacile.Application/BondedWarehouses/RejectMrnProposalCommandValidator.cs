// <copyright file="RejectMrnProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="RejectMrnProposalCommand"/>.
/// </summary>
public sealed class RejectMrnProposalCommandValidator : AbstractValidator<RejectMrnProposalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectMrnProposalCommandValidator"/> class.
    /// </summary>
    public RejectMrnProposalCommandValidator()
    {
        _ = RuleFor(x => x.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
