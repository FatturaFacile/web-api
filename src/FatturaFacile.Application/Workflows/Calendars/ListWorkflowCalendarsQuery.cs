// <copyright file="ListWorkflowCalendarsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>The calendars, the default one first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWorkflowCalendarsQuery(GridRequest Grid) : IQuery<GridResult<WorkflowCalendarDto>>;
