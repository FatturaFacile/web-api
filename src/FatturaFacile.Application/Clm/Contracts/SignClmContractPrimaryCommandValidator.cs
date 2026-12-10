// <copyright file="SignClmContractPrimaryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="SignClmContractPrimaryCommand"/> (Laravel "SignClmPrimaryRequest").
/// </summary>
public sealed class SignClmContractPrimaryCommandValidator : AbstractValidator<SignClmContractPrimaryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SignClmContractPrimaryCommandValidator"/> class.
    /// </summary>
    public SignClmContractPrimaryCommandValidator()
    {
        _ = RuleFor(c => c.SignerName).MaximumLength(ClmContractAgreement.TitleMaxLength);
    }
}
