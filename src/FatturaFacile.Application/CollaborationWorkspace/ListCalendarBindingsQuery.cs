// <copyright file="ListCalendarBindingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Lists the calendars the member bound.</summary>
public sealed record ListCalendarBindingsQuery : IRequest<IReadOnlyList<CalendarBindingDto>>;
