// <copyright file="GenerateRtiBillingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates the run period.</summary>
public sealed class GenerateRtiBillingsCommandValidator : AbstractValidator<GenerateRtiBillingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateRtiBillingsCommandValidator"/> class.</summary>
    public GenerateRtiBillingsCommandValidator()
    {
        _ = RuleFor(c => c.Input.PeriodStart).NotNull().OverridePropertyName("period_start");
        _ = RuleFor(c => c.Input.PeriodEnd).NotNull().GreaterThanOrEqualTo(c => c.Input.PeriodStart).OverridePropertyName("period_end");
        _ = RuleFor(c => c.Input.CounterpartyType).Must(v => v is null || RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
    }
}
