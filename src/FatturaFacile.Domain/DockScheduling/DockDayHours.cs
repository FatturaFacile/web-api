// <copyright file="DockDayHours.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The opening hours of one weekday ("HH:mm").</summary>
/// <param name="Open">The open.</param>
/// <param name="Close">The close.</param>
/// <param name="Breaks">The breaks.</param>
public sealed record DockDayHours(string Open, string Close, IReadOnlyList<DockBreak>? Breaks);
