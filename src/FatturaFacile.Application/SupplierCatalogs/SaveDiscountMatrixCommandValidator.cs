// <copyright file="SaveDiscountMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="SaveDiscountMatrixCommand"/>.</summary>
public sealed class SaveDiscountMatrixCommandValidator : AbstractValidator<SaveDiscountMatrixCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDiscountMatrixCommandValidator"/> class.
    /// </summary>
    public SaveDiscountMatrixCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotNull().When(c => c.Id is null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.SupplierId).Null().When(c => c.Id is not null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.RuleType).NotEmpty().When(c => c.Id is null).OverridePropertyName("rule_type");
        _ = RuleFor(c => c.Input.RuleType).Must(v => v is null || CatalogVocabulary.RuleTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("rule_type");
        _ = RuleFor(c => c.Input.Code).NotEmpty().When(c => c.Id is null).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Code).MaximumLength(60).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Description).MaximumLength(255).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Discount1).InclusiveBetween(0m, 100m).OverridePropertyName("discount_1");
        _ = RuleFor(c => c.Input.Discount2).InclusiveBetween(0m, 100m).OverridePropertyName("discount_2");
        _ = RuleFor(c => c.Input.Discount3).InclusiveBetween(0m, 100m).OverridePropertyName("discount_3");
        _ = RuleFor(c => c.Input.NetOverridePrice).GreaterThanOrEqualTo(0m).OverridePropertyName("net_override_price");
        _ = RuleFor(c => c.Input.MultiplierOverride).Must(v => v is null || CatalogVocabulary.PriceUnits.Contains(v.Value)).OverridePropertyName("multiplier_override");
        _ = RuleFor(c => c.Input.ValidUntil).Must((c, until) => until is null || c.Input.ValidFrom is null || until >= c.Input.ValidFrom).OverridePropertyName("valid_until");
    }
}
