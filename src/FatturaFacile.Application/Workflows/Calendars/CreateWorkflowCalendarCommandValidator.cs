// <copyright file="CreateWorkflowCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Rules of <see cref="CreateWorkflowCalendarCommand"/>.</summary>
public sealed class CreateWorkflowCalendarCommandValidator : AbstractValidator<CreateWorkflowCalendarCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowCalendarCommandValidator"/> class.</summary>
    public CreateWorkflowCalendarCommandValidator()
    {
        this.Check((command, failures) => WorkflowCalendarRules.Check(failures, command.Fields, creating: true));
    }
}
