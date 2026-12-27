// <copyright file="CalendarAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The access to one calendar of one member.</summary>
/// <param name="Provider">The calendar provider.</param>
/// <param name="Token">The access token.</param>
/// <param name="CalendarId">The calendar.</param>
public sealed record CalendarAccess(string Provider, string Token, string CalendarId);
