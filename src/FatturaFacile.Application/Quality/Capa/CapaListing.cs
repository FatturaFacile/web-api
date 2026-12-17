// <copyright file="CapaListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>The grid columns of the action list.</summary>
public static class CapaListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityCapaAction> Columns { get; } = new GridColumnMap<QualityCapaAction>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("title", x => x.Title)
        .Add("type", x => x.Type)
        .Add("status", x => x.Status)
        .Add("due_date", x => x.DueDate)
        .Add("effectiveness_check_due_date", x => x.EffectivenessCheckDueDate)
        .Add("nonconformity_id", x => x.NonconformityId)
        .Add("owner_id", x => x.OwnerId);
}
