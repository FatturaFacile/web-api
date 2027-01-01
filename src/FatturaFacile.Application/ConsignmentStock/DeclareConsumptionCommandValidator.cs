// <copyright file="DeclareConsumptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="DeclareConsumptionCommand"/>.
/// </summary>
public sealed class DeclareConsumptionCommandValidator : AbstractValidator<DeclareConsumptionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DeclareConsumptionCommandValidator"/> class.
    /// </summary>
    public DeclareConsumptionCommandValidator()
    {
        _ = RuleFor(c => c.Lines).NotEmpty().OverridePropertyName("lines");
        _ = RuleFor(c => c.Mode)
            .Must(m => m is not null && ConsignmentVocabulary.ConsumptionModes.Contains(m, StringComparer.Ordinal))
            .OverridePropertyName("mode")
            .WithMessage("The selected mode is invalid.");
        _ = RuleFor(c => c.Notes).MaximumLength(2000).OverridePropertyName("notes");
        _ = RuleFor(c => c.Lines)
            .Must(lines => lines.GroupBy(l => l.ProductId).All(g => !g.Skip(1).Any()))
            .OverridePropertyName("lines")
            .WithMessage("A product can appear on one line only.");
        _ = RuleForEach(c => c.Lines).ChildRules(l =>
        {
            _ = l.RuleFor(x => x.ProductId).NotNull();
            _ = l.RuleFor(x => x.ConsumedQty).GreaterThanOrEqualTo(0m);
            _ = l.RuleFor(x => x.CountedRemainingQty).GreaterThanOrEqualTo(0m);
        }).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines)
            .Must(lines => lines.All(l => l.ConsumedQty is not null))
            .When(c => string.Equals(c.Mode, ConsignmentVocabulary.DirectMode, StringComparison.Ordinal))
            .OverridePropertyName("lines")
            .WithMessage("The consumed quantity is required on every line.");
    }
}
