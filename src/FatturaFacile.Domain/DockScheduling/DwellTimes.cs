// <copyright file="DwellTimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The instants of a truck visit used to compute its dwell time.</summary>
/// <param name="ScheduledStart">The scheduled start.</param>
/// <param name="Arrival">The arrival.</param>
/// <param name="Called">The called.</param>
/// <param name="Started">The started.</param>
/// <param name="Completed">The completed.</param>
/// <param name="Exit">The exit.</param>
public sealed record DwellTimes(DateTime? ScheduledStart, DateTime? Arrival, DateTime? Called, DateTime? Started, DateTime? Completed, DateTime? Exit);
