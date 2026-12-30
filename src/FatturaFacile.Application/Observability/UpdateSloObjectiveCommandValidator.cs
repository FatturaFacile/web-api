// <copyright file="UpdateSloObjectiveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="UpdateSloObjectiveCommand"/>.</summary>
public sealed class UpdateSloObjectiveCommandValidator : AbstractValidator<UpdateSloObjectiveCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateSloObjectiveCommandValidator"/> class.</summary>
    public UpdateSloObjectiveCommandValidator()
    {
        _ = RuleFor(c => c.AvailabilityTarget).NotNull().InclusiveBetween(50, 100).OverridePropertyName("availability_target");
        _ = RuleFor(c => c.LatencyTargetMs).NotNull().InclusiveBetween(1, 600_000).OverridePropertyName("latency_target_ms");
        _ = RuleFor(c => c.LatencyComplianceTarget).NotNull().InclusiveBetween(50, 100).OverridePropertyName("latency_compliance_target");
        _ = RuleFor(c => c.WindowDays).NotNull().InclusiveBetween(1, 90).OverridePropertyName("window_days");
    }
}
