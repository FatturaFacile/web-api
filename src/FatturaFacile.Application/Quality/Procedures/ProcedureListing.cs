// <copyright file="ProcedureListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>The grid columns of procedures.</summary>
public static class ProcedureListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityProcedure> Columns { get; } = new GridColumnMap<QualityProcedure>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("version", x => x.Version)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("review_due_date", x => x.ReviewDueDate);
}
