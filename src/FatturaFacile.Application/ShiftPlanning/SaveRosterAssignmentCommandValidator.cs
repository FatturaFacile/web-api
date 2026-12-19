// <copyright file="SaveRosterAssignmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="SaveRosterAssignmentCommand"/>.</summary>
public sealed class SaveRosterAssignmentCommandValidator : AbstractValidator<SaveRosterAssignmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRosterAssignmentCommandValidator"/> class.</summary>
    public SaveRosterAssignmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.AssignmentId is null && command.RosterSchedulePeriodId is null)
            {
                context.AddFailure("roster_schedule_period_id", "The roster schedule period id field is required.");
            }

            if (command.ShiftDate is null)
            {
                context.AddFailure("shift_date", "The shift date field is required.");
            }

            if (command.ShiftTemplateId is null)
            {
                context.AddFailure("shift_template_id", "The shift template id field is required.");
            }
        });
    }
}
