// <copyright file="EightDListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The grid columns of the 8D reports.</summary>
public static class EightDListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QmcEightDReport> Columns { get; } = new GridColumnMap<QmcEightDReport>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("title", x => x.Title)
        .Add("origin", x => x.Origin)
        .Add("kind", x => x.Kind)
        .Add("status", x => x.Status)
        .Add("current_discipline", x => x.CurrentDiscipline)
        .Add("leader_id", x => x.LeaderId)
        .Add("target_date", x => x.TargetDate)
        .Add("created_at", x => x.CreatedAt);
}
