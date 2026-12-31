// <copyright file="ListWorkflowHolidaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>The holidays of a calendar by date.</summary>
/// <param name="CalendarId">The calendar.</param>
/// <param name="Year">One year only, when given.</param>
public sealed record ListWorkflowHolidaysQuery(Guid CalendarId, int? Year) : IQuery<IReadOnlyList<WorkflowHolidayDto>>;
