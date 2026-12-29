// <copyright file="VatExtractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="VatExtractionCommand"/>.
/// </summary>
public sealed class VatExtractionCommandValidator : AbstractValidator<VatExtractionCommand>
{
    private static readonly string[] Extractions =
    [
        BondedWarehouseVocabulary.ExtractionTd22,
        BondedWarehouseVocabulary.ExtractionTd23,
        BondedWarehouseVocabulary.ExtractionLetterOfIntent,
    ];

    /// <summary>Initializes a new instance of the <see cref="VatExtractionCommandValidator"/> class.</summary>
    public VatExtractionCommandValidator()
    {
        _ = RuleFor(x => x.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.MovementType).NotEmpty().Must(v => v is null || Extractions.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected movement type is invalid.").OverridePropertyName("movement_type");
        _ = RuleFor(x => x.MovementDate).NotNull().OverridePropertyName("movement_date");
        _ = RuleFor(x => x.ProductId).NotEmpty().OverridePropertyName("product_id");
        _ = RuleFor(x => x.LotReference).MaximumLength(100).OverridePropertyName("lot_reference");
        _ = RuleFor(x => x.Quantity).NotNull().GreaterThan(0m).OverridePropertyName("quantity");
        _ = RuleFor(x => x.BaseGoodsValue).NotNull().GreaterThanOrEqualTo(0m).OverridePropertyName("base_goods_value");
        _ = RuleFor(x => x.StorageAndProcessingServicesValue).GreaterThanOrEqualTo(0m)
            .OverridePropertyName("storage_and_processing_services_value");
        _ = RuleFor(x => x.VatRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("vat_rate_percent");
        _ = RuleFor(x => x.F24PaymentReference).MaximumLength(60).OverridePropertyName("f24_payment_reference");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
        When(x => string.Equals(x.MovementType, BondedWarehouseVocabulary.ExtractionTd23, StringComparison.Ordinal), () =>
        {
            _ = RuleFor(x => x.F24PaymentReference).NotEmpty().WithMessage("The F24 payment reference is required for a TD23.")
                .OverridePropertyName("f24_payment_reference");
            _ = RuleFor(x => x.F24PaymentDate).NotNull().WithMessage("The F24 payment date is required for a TD23.")
                .OverridePropertyName("f24_payment_date");
        }).Otherwise(() =>
        {
            _ = RuleFor(x => x.F24PaymentReference).Empty().WithMessage("The F24 payment applies to TD23 extractions only.")
                .OverridePropertyName("f24_payment_reference");
            _ = RuleFor(x => x.F24PaymentDate).Null().WithMessage("The F24 payment applies to TD23 extractions only.")
                .OverridePropertyName("f24_payment_date");
        });
    }
}
