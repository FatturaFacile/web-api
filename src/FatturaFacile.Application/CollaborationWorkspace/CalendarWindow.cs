// <copyright file="CalendarWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The days that are synchronised.</summary>
/// <param name="From">The first moment, UTC.</param>
/// <param name="To">The last moment, UTC.</param>
public sealed record CalendarWindow(DateTime From, DateTime To);
