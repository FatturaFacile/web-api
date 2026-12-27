// <copyright file="ErpCalendarItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>An ERP record to publish to a calendar.</summary>
/// <param name="EntityId">The record.</param>
/// <param name="Content">What the event says.</param>
public sealed record ErpCalendarItem(Guid EntityId, CalendarEventContent Content);
