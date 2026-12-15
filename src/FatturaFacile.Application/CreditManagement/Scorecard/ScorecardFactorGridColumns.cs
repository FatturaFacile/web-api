// <copyright file="ScorecardFactorGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The grid columns of the scorecard factors.</summary>
public static class ScorecardFactorGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditScorecardFactor> Map { get; } = new GridColumnMap<CreditScorecardFactor>()
        .Add("id", e => e.Id)
        .Add("code", e => e.Code)
        .Add("name", e => e.Name)
        .Add("source", e => e.Source)
        .Add("weight", e => e.Weight)
        .Add("is_active", e => e.IsActive)
        .Add("sort_order", e => e.SortOrder);
}
