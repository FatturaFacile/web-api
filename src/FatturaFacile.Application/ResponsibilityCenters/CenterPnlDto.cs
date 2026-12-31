// <copyright file="CenterPnlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The profit and loss of one center.</summary>
/// <param name="Center">The center.</param>
/// <param name="Period">The period.</param>
/// <param name="Scorecard">The figures, descendants included.</param>
/// <param name="Children">The direct children, each with its descendants.</param>
public sealed record CenterPnlDto(CenterRefDto Center, PeriodDto Period, ScorecardDto Scorecard, IReadOnlyList<CenterScorecardDto> Children);
