// <copyright file="CompleteGovObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="CompleteGovObligationCommand"/>.</summary>
public sealed class CompleteGovObligationCommandValidator : AbstractValidator<CompleteGovObligationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteGovObligationCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public CompleteGovObligationCommandValidator(GovernanceClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Input.CompletedOn).Must(d => d is null || d <= clock.Today)
            .WithMessage("The completion date cannot be in the future.").OverridePropertyName("completed_on");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("notes");
    }
}
