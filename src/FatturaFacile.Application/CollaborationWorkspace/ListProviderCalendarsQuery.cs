// <copyright file="ListProviderCalendarsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Lists the calendars of the linked account.</summary>
/// <param name="Provider">The calendar provider of the route.</param>
public sealed record ListProviderCalendarsQuery(string Provider) : IRequest<IReadOnlyList<ExternalCalendarDto>>;
