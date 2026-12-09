// <copyright file="RecordBriefingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Validates a briefing.
/// </summary>
public sealed class RecordBriefingCommandValidator : AbstractValidator<RecordBriefingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordBriefingCommandValidator"/> class.
    /// </summary>
    public RecordBriefingCommandValidator()
    {
        _ = RuleFor(c => c.InstructorId)
            .NotNull()
            .WithMessage("The instructor id field is required.")
            .OverridePropertyName("instructor_id");
    }
}
