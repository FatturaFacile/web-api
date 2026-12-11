// <copyright file="ContractVersionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// The columns of the contract text versions grid.
/// </summary>
public static class ContractVersionGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ContractDocumentVersion> Map { get; } = new GridColumnMap<ContractDocumentVersion>()
        .Add("id", v => v.Id)
        .Add("version_no", v => v.VersionNo)
        .Add("source", v => v.Source)
        .Add("round_id", v => v.RoundId)
        .Add("author_id", v => v.AuthorId)
        .Add("created_at", v => v.CreatedAt);
}
