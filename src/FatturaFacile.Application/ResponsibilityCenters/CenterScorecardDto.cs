// <copyright file="CenterScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A center with its figures.</summary>
/// <param name="Center">The center.</param>
/// <param name="Scorecard">The figures.</param>
public sealed record CenterScorecardDto(CenterRefDto Center, ScorecardDto Scorecard);
