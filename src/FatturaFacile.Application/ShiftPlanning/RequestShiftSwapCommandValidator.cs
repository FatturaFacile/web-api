// <copyright file="RequestShiftSwapCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="RequestShiftSwapCommand"/>.</summary>
public sealed class RequestShiftSwapCommandValidator : AbstractValidator<RequestShiftSwapCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestShiftSwapCommandValidator"/> class.</summary>
    public RequestShiftSwapCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ShiftAssignmentId is null)
            {
                context.AddFailure("shift_assignment_id", "The shift assignment id field is required.");
            }
        });
    }
}
