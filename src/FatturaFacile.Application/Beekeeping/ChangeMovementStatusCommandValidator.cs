// <copyright file="ChangeMovementStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="ChangeMovementStatusCommand"/>.
/// </summary>
public sealed class ChangeMovementStatusCommandValidator : AbstractValidator<ChangeMovementStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeMovementStatusCommandValidator"/> class.
    /// </summary>
    public ChangeMovementStatusCommandValidator()
    {
        _ = RuleFor(x => x.Status)
            .Must(value => BeekeepingVocabulary.MovementStatuses.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("status")
            .WithMessage("The selected status is invalid.");
    }
}
