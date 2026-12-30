// <copyright file="SaveDashboardLayoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a saved layout.</summary>
public sealed class SaveDashboardLayoutCommandValidator : AbstractValidator<SaveDashboardLayoutCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveDashboardLayoutCommandValidator"/> class.</summary>
    public SaveDashboardLayoutCommandValidator()
    {
        _ = RuleFor(c => c.Layout)
            .NotEmpty()
            .Must(v => v is null || v.Count <= DashboardGrid.MaxWidgets)
            .WithMessage("A dashboard can have at most 30 widgets.")
            .Must(v => v?.Where(p => p.Id is not null).GroupBy(p => p.Id).All(g => g.Take(2).Count() == 1) != false)
            .WithMessage("Each widget can appear once.")
            .OverridePropertyName("layout");
        _ = RuleForEach(c => c.Layout).ChildRules(entry =>
        {
            _ = entry.RuleFor(p => p.Id).NotEmpty().OverridePropertyName("id");
            _ = entry.RuleFor(p => p.X).NotNull().InclusiveBetween(0, 11).OverridePropertyName("x");
            _ = entry.RuleFor(p => p.Y).NotNull().InclusiveBetween(0, 1000).OverridePropertyName("y");
            _ = entry.RuleFor(p => p.W).NotNull().InclusiveBetween(1, 12).OverridePropertyName("w");
            _ = entry.RuleFor(p => p.H).NotNull().InclusiveBetween(1, 40).OverridePropertyName("h");
        }).OverridePropertyName("layout");
    }
}
