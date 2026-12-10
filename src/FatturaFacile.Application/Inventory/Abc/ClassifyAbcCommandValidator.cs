// <copyright file="ClassifyAbcCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Validates <see cref="ClassifyAbcCommand"/> (the legacy "WmsQueryRequest" of the route "inventory.abc-classification.run").
/// </summary>
public sealed class ClassifyAbcCommandValidator : AbstractValidator<ClassifyAbcCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ClassifyAbcCommandValidator"/> class.
    /// </summary>
    public ClassifyAbcCommandValidator()
    {
        this.Required(c => c.PeriodDays.Value, "period_days");
        this.BetweenInt(c => c.PeriodDays.Value, "period_days", 1, 3650);
        _ = When(c => c.AShare.HasValue, () =>
        {
            this.Required(c => c.AShare.Value, "a_share");
            this.Between(c => c.AShare.Value, "a_share", 0m, 100m, exclusiveMin: true, exclusiveMax: true);
        });
        _ = When(c => c.BShare.HasValue, () =>
        {
            this.Required(c => c.BShare.Value, "b_share");
            this.Between(c => c.BShare.Value, "b_share", 0m, 100m, exclusiveMin: true);
        });
    }
}
