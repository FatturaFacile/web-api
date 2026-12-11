// <copyright file="SignContractSignatureRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Validates <see cref="SignContractSignatureRequestCommand"/> (Laravel "SignContractRequest").
/// </summary>
public sealed class SignContractSignatureRequestCommandValidator : AbstractValidator<SignContractSignatureRequestCommand>
{
    /// <summary>The longest token.</summary>
    public const int TokenMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="SignContractSignatureRequestCommandValidator"/> class.
    /// </summary>
    public SignContractSignatureRequestCommandValidator()
    {
        _ = RuleFor(c => c.Token).NotEmpty().MaximumLength(TokenMaxLength);
    }
}
