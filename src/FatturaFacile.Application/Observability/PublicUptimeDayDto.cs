// <copyright file="PublicUptimeDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The availability of one day.</summary>
/// <param name="Day">The day (UTC).</param>
/// <param name="AvailabilityPercent">Percent, or null without data.</param>
public sealed record PublicUptimeDayDto(DateOnly Day, double? AvailabilityPercent);
