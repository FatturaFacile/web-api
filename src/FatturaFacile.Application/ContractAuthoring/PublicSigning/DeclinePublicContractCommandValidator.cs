// <copyright file="DeclinePublicContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Validates <see cref="DeclinePublicContractCommand"/> (Laravel "PublicDeclineSigningRequest"): the reason is required, at most 500
/// characters.
/// </summary>
public sealed class DeclinePublicContractCommandValidator : AbstractValidator<DeclinePublicContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeclinePublicContractCommandValidator"/> class.
    /// </summary>
    public DeclinePublicContractCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().MaximumLength(ContractSigner.DeclineReasonMaxLength);
    }
}
