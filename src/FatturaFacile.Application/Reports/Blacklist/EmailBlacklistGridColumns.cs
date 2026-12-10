// <copyright file="EmailBlacklistGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Reports;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// The columns of the suppression list grid.
/// </summary>
public static class EmailBlacklistGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<EmailBlacklistEntry> Map { get; } = new GridColumnMap<EmailBlacklistEntry>()
        .Add("id", e => e.Id)
        .Add("email", e => e.Email)
        .Add("reason", e => e.Reason)
        .Add("created_at", e => e.CreatedAt);
}
