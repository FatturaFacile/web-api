// <copyright file="QuoteTaxQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="QuoteTaxQuery"/>.
/// </summary>
public sealed class QuoteTaxQueryValidator : AbstractValidator<QuoteTaxQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuoteTaxQueryValidator"/> class.
    /// </summary>
    public QuoteTaxQueryValidator()
    {
        _ = RuleFor(x => x.Country)
            .Must(value => BeekeepingVocabulary.Countries.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("country")
            .WithMessage("The selected country is invalid.");
        _ = RuleFor(x => x.ProductKind)
            .Must(value => BeekeepingVocabulary.ProductKinds.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("product_kind")
            .WithMessage("The selected product kind is invalid.");
        _ = RuleFor(x => x.SaleChannel)
            .Must(value => BeekeepingVocabulary.SaleChannels.Contains(value, StringComparer.Ordinal))
            .When(x => x.SaleChannel is not null)
            .OverridePropertyName("sale_channel")
            .WithMessage("The selected sale channel is invalid.");
        _ = RuleFor(x => x.NetAmount)
            .NotNull()
            .OverridePropertyName("net_amount")
            .WithMessage("The net amount field is required.");
        _ = RuleFor(x => x.NetAmount).InclusiveBetween(0m, 999_999_999m).OverridePropertyName("net_amount");
    }
}
