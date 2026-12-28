// <copyright file="ScheduleCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ScheduleCampaignCommand"/>.</summary>
public sealed class ScheduleCampaignCommandValidator : AbstractValidator<ScheduleCampaignCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScheduleCampaignCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public ScheduleCampaignCommandValidator(TimeProvider clock)
    {
        _ = RuleFor(c => c.Input.ScheduledAt).Must(v => v > clock.GetUtcNow())
            .OverridePropertyName("scheduled_at").WithMessage("The time must lie in the future.");
    }
}
