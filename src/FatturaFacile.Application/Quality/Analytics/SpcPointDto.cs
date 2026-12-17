// <copyright file="SpcPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>One inspection of a control chart.</summary>
/// <param name="Key">The inspection.</param>
/// <param name="Number">The number of the inspection.</param>
/// <param name="LotCode">The lot.</param>
/// <param name="InspectedAt">The time of the inspection.</param>
/// <param name="N">The number of values.</param>
/// <param name="Mean">The mean.</param>
/// <param name="Range">The range.</param>
/// <param name="OutOfControl">Whether it is outside the control limits.</param>
/// <param name="OutOfSpec">Whether it is outside the specification.</param>
public sealed record SpcPointDto(Guid Key, string Number, string? LotCode, DateTime? InspectedAt, int N, decimal Mean, decimal Range, bool OutOfControl, bool OutOfSpec);
