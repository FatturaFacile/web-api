// <copyright file="SyncCommissionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Validates <see cref="SyncCommissionsCommand"/> (the rules of the Laravel "SyncCommissionsRequest"): the two days come together
/// and the end is not before the start.
/// </summary>
public sealed class SyncCommissionsCommandValidator : AbstractValidator<SyncCommissionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SyncCommissionsCommandValidator"/> class.
    /// </summary>
    public SyncCommissionsCommandValidator()
    {
        _ = RuleFor(c => c.From.Value)
            .NotNull()
            .WithMessage("The from field is required when to is present.")
            .When(c => c.To.Value is not null)
            .OverridePropertyName("from");
        _ = RuleFor(c => c.To.Value)
            .NotNull()
            .WithMessage("The to field is required when from is present.")
            .When(c => c.From.Value is not null)
            .OverridePropertyName("to");
        _ = RuleFor(c => c.To.Value)
            .Must((command, to) => to is null || command.From.Value is not { } from || to.Value >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
