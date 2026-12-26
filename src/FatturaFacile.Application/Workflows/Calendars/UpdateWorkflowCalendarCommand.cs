// <copyright file="UpdateWorkflowCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Changes a calendar.</summary>
/// <param name="Id">The calendar.</param>
/// <param name="Fields">The fields that were sent.</param>
public sealed record UpdateWorkflowCalendarCommand(Guid Id, WorkflowCalendarFields Fields) : ICommand<WorkflowCalendarDto>;
