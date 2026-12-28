// <copyright file="ReserveRetailStockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="ReserveRetailStockCommand"/>.</summary>
public sealed class ReserveRetailStockCommandValidator : AbstractValidator<ReserveRetailStockCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReserveRetailStockCommandValidator"/> class.</summary>
    public ReserveRetailStockCommandValidator()
    {
        _ = RuleFor(c => c.Channel)
            .NotEmpty()
            .MaximumLength(30)
            .Must(v => v?.All(ch => char.IsLetterOrDigit(ch) || ch is '_' or '-') != false)
            .OverridePropertyName("channel");
        _ = RuleFor(c => c.Reference).NotEmpty().MaximumLength(120).OverridePropertyName("reference");
        _ = RuleFor(c => c.TtlMinutes).InclusiveBetween(0, 10080).OverridePropertyName("ttl_minutes");
        _ = RuleFor(c => c.Lines).NotEmpty().Must(l => l!.Count <= 100).When(c => c.Lines is not null, ApplyConditionTo.CurrentValidator).OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).NotNull().SetValidator(new RetailReservationLineInputValidator()).OverridePropertyName("lines");
    }
}
