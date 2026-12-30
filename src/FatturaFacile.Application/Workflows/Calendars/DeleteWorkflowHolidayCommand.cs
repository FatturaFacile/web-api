// <copyright file="DeleteWorkflowHolidayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Removes a holiday.</summary>
/// <param name="CalendarId">The calendar.</param>
/// <param name="HolidayId">The holiday.</param>
public sealed record DeleteWorkflowHolidayCommand(Guid CalendarId, Guid HolidayId) : ICommand<bool>;
