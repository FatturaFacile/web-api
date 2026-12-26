// <copyright file="CreateWorkflowCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Creates a calendar.</summary>
/// <param name="Fields">The calendar.</param>
public sealed record CreateWorkflowCalendarCommand(WorkflowCalendarFields Fields) : ICommand<WorkflowCalendarDto>;
