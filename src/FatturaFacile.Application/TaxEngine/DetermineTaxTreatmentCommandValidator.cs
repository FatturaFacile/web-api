// <copyright file="DetermineTaxTreatmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="DetermineTaxTreatmentCommand"/>.</summary>
public sealed class DetermineTaxTreatmentCommandValidator : AbstractValidator<DetermineTaxTreatmentCommand>
{
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="DetermineTaxTreatmentCommandValidator"/> class.</summary>
    public DetermineTaxTreatmentCommandValidator()
    {
        _ = RuleFor(c => c.SellerCountry).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.ShipFromCountry).Matches("^[A-Za-z]{2}$").When(c => !string.IsNullOrEmpty(c.ShipFromCountry));
        _ = RuleFor(c => c.ShipToCountry).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.BuyerType).NotEmpty().Must(v => TaxBuyerTypes.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected buyer type is invalid.");
        _ = RuleFor(c => c.ProductTaxGroup).NotEmpty().Must(v => TaxProductGroups.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected product tax group is invalid.");
        _ = RuleFor(c => c.NetAmount).NotNull().InclusiveBetween(0m, 999_999_999_999m);
        _ = RuleFor(c => c.Currency).NotEmpty().Matches("^[A-Za-z]{3}$");
        _ = RuleFor(c => c.InvoiceDate).NotNull();
        _ = RuleFor(c => c.ServicePeriodEndDate)
            .Must((c, end) => end >= c.ServicePeriodStartDate)
            .When(c => c.ServicePeriodStartDate is not null && c.ServicePeriodEndDate is not null)
            .WithMessage("The service period end date must be a date after or equal to the start date.");

        // The split walks the period interval by interval, so the period is bounded.
        _ = RuleFor(c => c.ServicePeriodEndDate)
            .Must((c, end) => end!.Value.DayNumber - (c.ServicePeriodStartDate ?? c.InvoiceDate!.Value).DayNumber <= 36_525)
            .When(c => c.ServicePeriodEndDate is not null && (c.ServicePeriodStartDate ?? c.InvoiceDate) is not null)
            .WithMessage("The service period cannot be longer than 100 years.");
        _ = RuleFor(c => c.BuyerVatNumber).MaximumLength(30);
        _ = RuleFor(c => c.DocumentLocale).Must(v => Languages.Contains(v, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.DocumentLocale)).WithMessage("The selected document locale is invalid.");
        _ = RuleFor(c => c.ConsignmentValueEur).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.ConsignmentTaxChf).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.AllocationMethod).Must(v => TaxAllocationMethods.All.Contains(v, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.AllocationMethod)).WithMessage("The selected allocation method is invalid.");
    }
}
