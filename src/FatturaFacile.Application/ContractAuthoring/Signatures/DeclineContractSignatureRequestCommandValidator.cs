// <copyright file="DeclineContractSignatureRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;
using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Validates <see cref="DeclineContractSignatureRequestCommand"/> (Laravel "DeclineSignatureRequest").
/// </summary>
public sealed class DeclineContractSignatureRequestCommandValidator : AbstractValidator<DeclineContractSignatureRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeclineContractSignatureRequestCommandValidator"/> class.
    /// </summary>
    public DeclineContractSignatureRequestCommandValidator()
    {
        _ = RuleFor(c => c.Token).NotEmpty().MaximumLength(SignContractSignatureRequestCommandValidator.TokenMaxLength);
        _ = RuleFor(c => c.Reason).NotEmpty().MaximumLength(ContractSigner.DeclineReasonMaxLength);
    }
}
