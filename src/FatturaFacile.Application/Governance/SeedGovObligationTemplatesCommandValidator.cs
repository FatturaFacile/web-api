// <copyright file="SeedGovObligationTemplatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="SeedGovObligationTemplatesCommand"/>.</summary>
public sealed class SeedGovObligationTemplatesCommandValidator : AbstractValidator<SeedGovObligationTemplatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SeedGovObligationTemplatesCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public SeedGovObligationTemplatesCommandValidator(GovernanceClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Input.Frameworks)
            .Must(f => f is { Count: > 0 }
                && new HashSet<string>(f, StringComparer.Ordinal).Count == f.Count
                && f.All(v => GovObligationTemplates.All.Any(t => string.Equals(t.Framework, v, StringComparison.Ordinal))))
            .WithMessage("Choose at least one framework with templates, each once.").OverridePropertyName("frameworks");
        _ = RuleFor(c => c.Input.FirstDueDate).Must(d => d is null || d >= clock.Today)
            .WithMessage("The first due date cannot be in the past.").OverridePropertyName("first_due_date");
    }
}
