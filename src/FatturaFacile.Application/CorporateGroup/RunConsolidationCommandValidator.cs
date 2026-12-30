// <copyright file="RunConsolidationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="RunConsolidationCommand"/>; the companies are checked by the handler.</summary>
public sealed class RunConsolidationCommandValidator : AbstractValidator<RunConsolidationCommand>
{
    private const decimal MaxRate = 1_000_000m;

    /// <summary>Initializes a new instance of the <see cref="RunConsolidationCommandValidator"/> class.</summary>
    public RunConsolidationCommandValidator()
    {
        _ = RuleFor(c => c.Name).MaximumLength(255);
        _ = RuleFor(c => c.PeriodStart).NotNull();
        _ = RuleFor(c => c.PeriodEnd)
            .NotNull()
            .Must((command, end) => !(end < command.PeriodStart))
            .WithMessage("The period end cannot precede the period start.");
        _ = RuleFor(c => c.GroupCurrency).Length(3);
        _ = RuleFor(c => c.ExchangeRates)
            .Must(rates => rates?.Values.All(rate => rate is > 0m and <= MaxRate) != false)
            .WithMessage("The exchange rates must be greater than 0.");
    }
}
