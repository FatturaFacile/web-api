// <copyright file="UpdateWorkflowCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Rules of <see cref="UpdateWorkflowCalendarCommand"/>.</summary>
public sealed class UpdateWorkflowCalendarCommandValidator : AbstractValidator<UpdateWorkflowCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowCalendarCommandValidator"/> class.</summary>
    public UpdateWorkflowCalendarCommandValidator()
    {
        this.Check((command, failures) => WorkflowCalendarRules.Check(failures, command.Fields, creating: false));
    }
}
