// <copyright file="CreateTaxRateVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Validates <see cref="CreateTaxRateVersionCommand"/>.</summary>
public sealed class CreateTaxRateVersionCommandValidator : AbstractValidator<CreateTaxRateVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateTaxRateVersionCommandValidator"/> class.</summary>
    /// <param name="jurisdictions">The jurisdictions.</param>
    public CreateTaxRateVersionCommandValidator(IRepository<TaxJurisdiction> jurisdictions)
    {
        _ = RuleFor(c => c.JurisdictionId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .MustAsync((id, cancellationToken) => jurisdictions.AnyAsync(j => j.Id == id!.Value, cancellationToken))
            .WithMessage("The selected jurisdiction id is invalid.");
        _ = RuleFor(c => c.RateType).NotEmpty().MaximumLength(30);
        _ = RuleFor(c => c.RatePercentage).NotNull().InclusiveBetween(0m, 100m);
        _ = RuleFor(c => c.Uncl5305CategoryCode).NotEmpty().Must(v => Uncl5305Categories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected uncl5305 category code is invalid.");
        _ = RuleFor(c => c.NaturaIvaCode).MaximumLength(10);
        _ = RuleFor(c => c.VatexCode).MaximumLength(30);
        _ = RuleFor(c => c.ValidFrom).NotNull();
        _ = RuleFor(c => c.ValidTo)
            .Must((c, to) => to >= c.ValidFrom)
            .When(c => c.ValidFrom is not null && c.ValidTo is not null)
            .WithMessage("The valid to field must be a date after or equal to valid from.");
        _ = RuleFor(c => c.DescriptionKey).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.LegalReference).MaximumLength(255).Matches(@"^[^\p{C}]*$");
    }
}
