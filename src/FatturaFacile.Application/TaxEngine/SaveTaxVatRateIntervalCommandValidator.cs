// <copyright file="SaveTaxVatRateIntervalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="SaveTaxVatRateIntervalCommand"/>.</summary>
public sealed class SaveTaxVatRateIntervalCommandValidator : AbstractValidator<SaveTaxVatRateIntervalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveTaxVatRateIntervalCommandValidator"/> class.</summary>
    public SaveTaxVatRateIntervalCommandValidator()
    {
        _ = RuleFor(c => c.ValidFromDate).NotNull();
        _ = RuleFor(c => c.ValidToDate)
            .Must((c, to) => to >= c.ValidFromDate)
            .When(c => c.ValidFromDate is not null && c.ValidToDate is not null)
            .WithMessage("The valid to date must be a date after or equal to the valid from date.");
        _ = RuleFor(c => c.PercentageRate).NotNull().InclusiveBetween(0m, 100m);
        _ = RuleFor(c => c.EstvFormCodeCh)
            .Must(v => GetTaxEngineDictionaryQueryHandler.EstvCodes.Contains(v, StringComparer.Ordinal))
            .When(c => !string.IsNullOrEmpty(c.EstvFormCodeCh))
            .WithMessage("The selected ESTV form code is invalid.");
        _ = RuleFor(c => c.SdiNaturaCodeIt)
            .Must(v => GetTaxEngineDictionaryQueryHandler.NaturaCodes.Contains(v, StringComparer.Ordinal))
            .When(c => !string.IsNullOrEmpty(c.SdiNaturaCodeIt))
            .WithMessage("The selected SDI natura code is invalid.");
    }
}
