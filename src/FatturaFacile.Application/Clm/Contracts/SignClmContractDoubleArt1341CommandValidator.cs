// <copyright file="SignClmContractDoubleArt1341CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="SignClmContractDoubleArt1341Command"/> (Laravel "SignClmDoubleArt1341Request").
/// </summary>
public sealed class SignClmContractDoubleArt1341CommandValidator : AbstractValidator<SignClmContractDoubleArt1341Command>
{
    private const int TextMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="SignClmContractDoubleArt1341CommandValidator"/> class.
    /// </summary>
    public SignClmContractDoubleArt1341CommandValidator()
    {
        _ = RuleFor(c => c.AcknowledgedClauseIds).NotEmpty();
        _ = RuleFor(c => c.AcknowledgmentConfirmed).NotNull();
        _ = RuleFor(c => c.AcknowledgmentText).MaximumLength(TextMaxLength);
        _ = RuleFor(c => c.SignerName).MaximumLength(ClmContractAgreement.TitleMaxLength);
    }
}
