// <copyright file="SaveOriginStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;
using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="SaveOriginStatusCommand"/>.</summary>
public sealed class SaveOriginStatusCommandValidator : AbstractValidator<SaveOriginStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveOriginStatusCommandValidator"/> class.
    /// </summary>
    public SaveOriginStatusCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotNull().When(c => c.Id is null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.SupplierId).Null().When(c => c.Id is not null).OverridePropertyName("supplier_id");
        _ = RuleFor(c => c.Input.ItemId).Null().When(c => c.Id is not null).OverridePropertyName("item_id");
        _ = RuleFor(c => c.Input.OriginCountry).NotEmpty().When(c => c.Id is null).OverridePropertyName("origin_country");
        _ = RuleFor(c => c.Input.OriginCountry).Must(v => v is null || (v.Length == 2 && v.All(char.IsAsciiLetter))).OverridePropertyName("origin_country");
        _ = RuleFor(c => c.Input.PreferentialStatus).NotEmpty().When(c => c.Id is null).OverridePropertyName("preferential_status");
        _ = RuleFor(c => c.Input.PreferentialStatus).Must(v => v is null || CatalogVocabulary.PreferentialStatuses.Contains(v, StringComparer.Ordinal)).OverridePropertyName("preferential_status");
        _ = RuleFor(c => c.Input.AgreementCode).MaximumLength(60).OverridePropertyName("agreement_code");
        _ = RuleFor(c => c.Input.HsCode).MaximumLength(12).Must(v => v?.All(ch => char.IsAsciiDigit(ch) || ch is '.' or ' ') != false).OverridePropertyName("hs_code");
        _ = RuleFor(c => c.Input.DutyRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("duty_rate_percent");
        _ = RuleFor(c => c.Input.PreferentialDutyRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("preferential_duty_rate_percent");
        _ = RuleFor(c => c.Input.ValidUntil).Must((c, until) => until is null || c.Input.ValidFrom is null || until >= c.Input.ValidFrom).OverridePropertyName("valid_until");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
