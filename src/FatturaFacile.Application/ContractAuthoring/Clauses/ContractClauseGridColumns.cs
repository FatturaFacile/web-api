// <copyright file="ContractClauseGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// The columns of the clause library grid.
/// </summary>
public static class ContractClauseGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ContractClause> Map { get; } = new GridColumnMap<ContractClause>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("title", c => c.Title)
        .Add("category", c => c.Category)
        .Add("status", c => c.Status)
        .Add("current_version_no", c => c.CurrentVersionNo)
        .Add("created_at", c => c.CreatedAt)
        .Add("updated_at", c => c.UpdatedAt);
}
