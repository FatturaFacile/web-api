// <copyright file="RegisterMrnLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="RegisterMrnLotCommand"/>.
/// </summary>
public sealed class RegisterMrnLotCommandValidator : AbstractValidator<RegisterMrnLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterMrnLotCommandValidator"/> class.
    /// </summary>
    public RegisterMrnLotCommandValidator()
    {
        _ = RuleFor(x => x.Lot.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.Lot.MrnNumber).NotEmpty()
            .Must(v => v is null || CustomsCodes.IsValidMrn(v)).WithMessage("The mrn number format is invalid.")
            .OverridePropertyName("mrn_number");
        _ = RuleFor(x => x.Lot.MrnItemNumber).InclusiveBetween(1, 999).OverridePropertyName("mrn_item_number");
        _ = RuleFor(x => x.Lot.DeclarationType).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.DeclarationTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected declaration type is invalid.").OverridePropertyName("declaration_type");
        _ = RuleFor(x => x.Lot.EntryDate).NotNull().OverridePropertyName("entry_date");
        _ = RuleFor(x => x.Lot.ProductId).NotEmpty().OverridePropertyName("product_id");
        _ = RuleFor(x => x.Lot.TaricHsCode).NotEmpty()
            .Must(v => v is null || CustomsCodes.IsValidTaric(v)).WithMessage("The taric hs code format is invalid.")
            .OverridePropertyName("taric_hs_code");
        _ = RuleFor(x => x.Lot.CountryOfOrigin).NotEmpty()
            .Must(v => v is null || (v.Length == 2 && v.All(char.IsAsciiLetter))).WithMessage("The country of origin must be 2 letters.")
            .OverridePropertyName("country_of_origin");
        _ = RuleFor(x => x.Lot.PreferentialAgreementCode).MaximumLength(30).OverridePropertyName("preferential_agreement_code");
        _ = RuleFor(x => x.Lot.PreferentialAgreementCode).NotEmpty().When(x => x.Lot.PreferentialOrigin == true)
            .OverridePropertyName("preferential_agreement_code");
        _ = RuleFor(x => x.Lot.InitialQuantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(999_999_999_999.9999m)
            .OverridePropertyName("initial_quantity");
        _ = RuleFor(x => x.Lot.UnitOfMeasure).MaximumLength(10).OverridePropertyName("unit_of_measure");
        _ = RuleFor(x => x.Lot.InitialNetWeightKg).NotNull().GreaterThanOrEqualTo(0m).OverridePropertyName("initial_net_weight_kg");
        _ = RuleFor(x => x.Lot.InitialGrossWeightKg).GreaterThanOrEqualTo(x => x.Lot.InitialNetWeightKg ?? 0m)
            .OverridePropertyName("initial_gross_weight_kg");
        _ = RuleFor(x => x.Lot.CustomsStatisticalValue).NotNull().GreaterThanOrEqualTo(0m).OverridePropertyName("customs_statistical_value");
        _ = RuleFor(x => x.Lot.DutyRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("duty_rate_percent");
        _ = RuleFor(x => x.Lot.VatRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("vat_rate_percent");
        _ = RuleFor(x => x.Lot.SuspendedDutyAmount).GreaterThanOrEqualTo(0m).OverridePropertyName("suspended_duty_amount");
        _ = RuleFor(x => x.Lot.SuspendedVatAmount).GreaterThanOrEqualTo(0m).OverridePropertyName("suspended_vat_amount");
    }
}
