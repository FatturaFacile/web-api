// <copyright file="CadImportListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>The sortable and filterable columns of import sessions.</summary>
public static class CadImportListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CadImportSession> Columns { get; } = new GridColumnMap<CadImportSession>()
        .Add("id", x => x.Id)
        .Add("session_code", x => x.SessionCode)
        .Add("cad_source_system", x => x.CadSourceSystem)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
