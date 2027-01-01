// <copyright file="RtiScheduleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The planned collection.</summary>
/// <param name="ScheduledFor">The scheduled for.</param>
/// <param name="RouteReference">The route reference.</param>
public sealed record RtiScheduleInput(DateOnly? ScheduledFor = null, string? RouteReference = null);
