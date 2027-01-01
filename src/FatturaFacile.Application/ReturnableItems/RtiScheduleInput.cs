// <copyright file="RtiScheduleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The planned collection.</summary>
public sealed record RtiScheduleInput(DateOnly? ScheduledFor = null, string? RouteReference = null);
