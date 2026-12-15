// <copyright file="ScoreGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>The grid columns of the scores.</summary>
public static class ScoreGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditScore> Map { get; } = new GridColumnMap<CreditScore>()
        .Add("id", e => e.Id)
        .Add("customer_id", e => e.CustomerId)
        .Add("score", e => e.Score)
        .Add("rating", e => e.Rating)
        .Add("risk_level", e => e.RiskLevel)
        .Add("scored_on", e => e.ScoredOn);
}
