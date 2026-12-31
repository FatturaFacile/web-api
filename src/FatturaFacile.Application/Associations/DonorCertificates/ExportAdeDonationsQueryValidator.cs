// <copyright file="ExportAdeDonationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Validates <see cref="ExportAdeDonationsQuery"/>.</summary>
public sealed class ExportAdeDonationsQueryValidator : AbstractValidator<ExportAdeDonationsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportAdeDonationsQueryValidator"/> class.</summary>
    public ExportAdeDonationsQueryValidator()
    {
        _ = RuleFor(x => x.Year).InclusiveBetween(2000, 2100).OverridePropertyName("year");
    }
}
