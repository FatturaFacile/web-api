// <copyright file="SendClmContractForSignatureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FluentValidation;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="SendClmContractForSignatureCommand"/> (Laravel "SendClmSignatureRequest").
/// </summary>
public sealed class SendClmContractForSignatureCommandValidator : AbstractValidator<SendClmContractForSignatureCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendClmContractForSignatureCommandValidator"/> class.
    /// </summary>
    public SendClmContractForSignatureCommandValidator()
    {
        _ = RuleFor(c => c.SignerName).NotEmpty().MaximumLength(ClmContractAgreement.TitleMaxLength);
        _ = RuleFor(c => c.SignerEmail).NotEmpty().EmailAddress().MaximumLength(ClmContractAgreement.TitleMaxLength);
        _ = RuleFor(c => c.Jurisdiction)
            .Must(jurisdiction => jurisdiction is null || ClmSignatureJurisdictions.All.Contains(jurisdiction, StringComparer.Ordinal))
            .WithMessage("The selected jurisdiction is invalid.");
    }
}
