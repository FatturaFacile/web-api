// <copyright file="RetailSyncConflictListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The columns of the conflict list.</summary>
public static class RetailSyncConflictListings
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RetailSyncConflict> Conflicts { get; } = new GridColumnMap<RetailSyncConflict>()
        .Add("reason", x => x.Reason)
        .Add("resolved_at", x => x.ResolvedAt)
        .Add("created_at", x => x.CreatedAt);
}
