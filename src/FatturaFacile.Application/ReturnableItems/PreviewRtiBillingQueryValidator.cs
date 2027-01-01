// <copyright file="PreviewRtiBillingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates the preview period.</summary>
public sealed class PreviewRtiBillingQueryValidator : AbstractValidator<PreviewRtiBillingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewRtiBillingQueryValidator"/> class.</summary>
    public PreviewRtiBillingQueryValidator()
    {
        _ = RuleFor(c => c.Input.PeriodStart).NotNull().OverridePropertyName("period_start");
        _ = RuleFor(c => c.Input.PeriodEnd).NotNull().GreaterThanOrEqualTo(c => c.Input.PeriodStart).OverridePropertyName("period_end");
        _ = RuleFor(c => c.Input.CounterpartyType).Must(v => v is null || RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
    }
}
