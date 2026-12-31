// <copyright file="RecordBatchAnalysisCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordBatchAnalysisCommand"/>.
/// </summary>
public sealed class RecordBatchAnalysisCommandValidator : AbstractValidator<RecordBatchAnalysisCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordBatchAnalysisCommandValidator"/> class.
    /// </summary>
    public RecordBatchAnalysisCommandValidator()
    {
        _ = RuleFor(x => x.TankCode.Value).MaximumLength(40).OverridePropertyName("tank_code");
        _ = RuleFor(x => x.MoisturePct.Value).InclusiveBetween(10m, 40m).OverridePropertyName("moisture_pct");
        _ = RuleFor(x => x.HmfMgKg.Value).InclusiveBetween(0m, 500m).OverridePropertyName("hmf_mg_kg");
        _ = RuleFor(x => x.OrganolepticNotes.Value).MaximumLength(2000).OverridePropertyName("organoleptic_notes");
    }
}
