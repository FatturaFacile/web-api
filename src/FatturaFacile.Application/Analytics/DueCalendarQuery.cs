// <copyright file="DueCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Open items by due date.</summary>
/// <param name="From">The first day; the start of the month by default.</param>
/// <param name="To">The last day; the end of that month by default.</param>
/// <param name="Direction">"in" or "out"; both when not given.</param>
/// <param name="ContactId">One counterparty.</param>
/// <param name="OverdueOnly">"1" or "true" to keep only overdue items.</param>
public sealed record DueCalendarQuery(string? From, string? To, string? Direction, Guid? ContactId, string? OverdueOnly) : IQuery<DueCalendarDto>;
