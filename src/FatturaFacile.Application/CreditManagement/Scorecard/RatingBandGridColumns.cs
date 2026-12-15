// <copyright file="RatingBandGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The grid columns of the rating bands.</summary>
public static class RatingBandGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditRatingBand> Map { get; } = new GridColumnMap<CreditRatingBand>()
        .Add("id", e => e.Id)
        .Add("code", e => e.Code)
        .Add("name", e => e.Name)
        .Add("min_score", e => e.MinScore)
        .Add("max_score", e => e.MaxScore)
        .Add("risk_level", e => e.RiskLevel)
        .Add("limit_multiplier", e => e.LimitMultiplier)
        .Add("limit_ceiling", e => e.LimitCeiling);
}
