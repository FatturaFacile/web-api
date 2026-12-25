// <copyright file="UpdateGroupCompanyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="UpdateGroupCompanyCommand"/>; the parent is checked by the handler.</summary>
public sealed class UpdateGroupCompanyCommandValidator : AbstractValidator<UpdateGroupCompanyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGroupCompanyCommandValidator"/> class.</summary>
    public UpdateGroupCompanyCommandValidator()
    {
        _ = RuleFor(c => c.LegalName.Value).NotEmpty().MaximumLength(255).When(c => c.LegalName.HasValue).OverridePropertyName("LegalName");
        _ = RuleFor(c => c.TradeName.Value).MaximumLength(255).OverridePropertyName("TradeName");
        _ = RuleFor(c => c.VatNumber.Value).MaximumLength(30).OverridePropertyName("VatNumber");
        _ = RuleFor(c => c.TaxCode.Value).MaximumLength(30).OverridePropertyName("TaxCode");
        _ = RuleFor(c => c.ConsolidationMethod.Value)
            .Must(method => method is not null && CompanyConsolidationMethods.All.Contains(method, StringComparer.Ordinal))
            .When(c => c.ConsolidationMethod.HasValue)
            .WithMessage("The selected consolidation method is invalid.")
            .OverridePropertyName("ConsolidationMethod");
        _ = RuleFor(c => c.OwnershipPercentage.Value)
            .NotNull()
            .InclusiveBetween(0m, 100m)
            .When(c => c.OwnershipPercentage.HasValue)
            .OverridePropertyName("OwnershipPercentage");
        _ = RuleFor(c => c.SharesMasterData.Value).NotNull().When(c => c.SharesMasterData.HasValue).OverridePropertyName("SharesMasterData");
        _ = RuleFor(c => c.IsActive.Value).NotNull().When(c => c.IsActive.HasValue).OverridePropertyName("IsActive");
    }
}
