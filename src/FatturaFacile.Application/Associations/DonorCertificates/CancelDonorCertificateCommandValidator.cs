// <copyright file="CancelDonorCertificateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Validates <see cref="CancelDonorCertificateCommand"/>.</summary>
public sealed class CancelDonorCertificateCommandValidator : AbstractValidator<CancelDonorCertificateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelDonorCertificateCommandValidator"/> class.</summary>
    public CancelDonorCertificateCommandValidator()
    {
        _ = RuleFor(x => x.Reason).NotEmpty().MaximumLength(500).OverridePropertyName("reason");
    }
}
