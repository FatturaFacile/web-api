// <copyright file="PreviewDonorCertificatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Validates <see cref="PreviewDonorCertificatesQuery"/>.</summary>
public sealed class PreviewDonorCertificatesQueryValidator : AbstractValidator<PreviewDonorCertificatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewDonorCertificatesQueryValidator"/> class.</summary>
    public PreviewDonorCertificatesQueryValidator()
    {
        _ = RuleFor(x => x.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
    }
}
