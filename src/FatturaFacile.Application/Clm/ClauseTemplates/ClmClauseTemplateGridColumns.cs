// <copyright file="ClmClauseTemplateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// The columns of the clause template grid.
/// </summary>
public static class ClmClauseTemplateGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ClmClauseTemplate> Map { get; } = new GridColumnMap<ClmClauseTemplate>()
        .Add("id", t => t.Id)
        .Add("code", t => t.Code)
        .Add("category", t => t.Category)
        .Add("title", t => t.Title)
        .Add("is_onerous_art_1341", t => t.IsOnerousArt1341)
        .Add("governing_law", t => t.GoverningLaw)
        .Add("version", t => t.Version)
        .Add("is_active", t => t.IsActive)
        .Add("sort_order", t => t.SortOrder)
        .Add("created_at", t => t.CreatedAt);
}
