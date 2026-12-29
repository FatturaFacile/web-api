// <copyright file="SaveAuthorizationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="SaveAuthorizationCommand"/>.
/// </summary>
public sealed class SaveAuthorizationCommandValidator : AbstractValidator<SaveAuthorizationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveAuthorizationCommandValidator"/> class.
    /// </summary>
    public SaveAuthorizationCommandValidator()
    {
        _ = RuleFor(x => x.WarehouseId).NotEmpty().OverridePropertyName("warehouse_id");
        _ = RuleFor(x => x.AuthorizationCode).NotEmpty().MaximumLength(60).OverridePropertyName("authorization_code");
        _ = RuleFor(x => x.CustomsOfficeCode).NotEmpty().MaximumLength(30).OverridePropertyName("customs_office_code");
        _ = RuleFor(x => x.RegimeType).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.RegimeTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected regime type is invalid.").OverridePropertyName("regime_type");
        _ = RuleFor(x => x.WarehouseSubtype).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.WarehouseSubtypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected warehouse subtype is invalid.").OverridePropertyName("warehouse_subtype");
        _ = RuleFor(x => x.CguGuaranteeReference).MaximumLength(80).OverridePropertyName("cgu_guarantee_reference");
        _ = RuleFor(x => x.CguMaxCeilingAmount).NotNull().InclusiveBetween(0m, 9_999_999_999_999.99m).OverridePropertyName("cgu_max_ceiling_amount");
        _ = RuleFor(x => x.Currency).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.Currencies.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected currency is invalid.").OverridePropertyName("currency");
        _ = RuleFor(x => x.AeoStatus).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.AeoStatuses.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected aeo status is invalid.").OverridePropertyName("aeo_status");
        _ = RuleFor(x => x.AeoCertificateNumber).MaximumLength(60).OverridePropertyName("aeo_certificate_number");
        _ = RuleFor(x => x.AeoCertificateNumber).NotEmpty()
            .When(x => !string.IsNullOrEmpty(x.AeoStatus) && !string.Equals(x.AeoStatus, BondedWarehouseVocabulary.AeoNone, StringComparison.Ordinal))
            .OverridePropertyName("aeo_certificate_number");
        _ = RuleFor(x => x.ValidFrom).NotNull().OverridePropertyName("valid_from");
        _ = RuleFor(x => x.ValidTo).GreaterThanOrEqualTo(x => x.ValidFrom)
            .When(x => x.ValidTo is not null && x.ValidFrom is not null)
            .OverridePropertyName("valid_to");
    }
}
