// <copyright file="ContractTemplateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// The columns of the contract template grid.
/// </summary>
public static class ContractTemplateGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ContractTemplate> Map { get; } = new GridColumnMap<ContractTemplate>()
        .Add("id", t => t.Id)
        .Add("name", t => t.Name)
        .Add("contract_kind", t => t.ContractKind)
        .Add("status", t => t.Status)
        .Add("created_at", t => t.CreatedAt)
        .Add("updated_at", t => t.UpdatedAt);
}
