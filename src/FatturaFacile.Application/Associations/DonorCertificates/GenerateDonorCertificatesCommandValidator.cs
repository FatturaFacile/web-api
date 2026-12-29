// <copyright file="GenerateDonorCertificatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Validates <see cref="GenerateDonorCertificatesCommand"/>.</summary>
public sealed class GenerateDonorCertificatesCommandValidator : AbstractValidator<GenerateDonorCertificatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateDonorCertificatesCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public GenerateDonorCertificatesCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Year).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("year");
        _ = RuleFor(x => x.DonorIds).Must(v => v is null || v.Count <= 1000).WithMessage("At most 1000 donors.").OverridePropertyName("donor_ids");
        _ = RuleFor(x => x.IssuedOn)
            .Must(v => v is null || v <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("The date must not be in the future.")
            .OverridePropertyName("issued_on");
    }
}
