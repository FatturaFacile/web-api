// <copyright file="IntrastatAnnualFlowsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The dispatches and arrivals of goods of a calendar year, against the 20 million euro of the extra statistical data.</summary>
/// <param name="Year">The year.</param>
/// <param name="Dispatches">The dispatches in euro.</param>
/// <param name="Arrivals">The arrivals in euro.</param>
/// <param name="DispatchesAbove">Whether the dispatches exceed the threshold.</param>
/// <param name="ArrivalsAbove">Whether the arrivals exceed the threshold.</param>
public sealed record IntrastatAnnualFlowsDto(int Year, long Dispatches, long Arrivals, bool DispatchesAbove, bool ArrivalsAbove);
