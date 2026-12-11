// <copyright file="ContractObligationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// The columns of the contract obligation grid.
/// </summary>
public static class ContractObligationGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ContractObligation> Map { get; } = new GridColumnMap<ContractObligation>()
        .Add("id", o => o.Id)
        .Add("contract_kind", o => o.ContractKind)
        .Add("contract_id", o => o.ContractId)
        .Add("type", o => o.Type)
        .Add("title", o => o.Title)
        .Add("responsible_party", o => o.ResponsibleParty)
        .Add("owner_user_id", o => o.OwnerUserId)
        .Add("due_date", o => o.DueDate)
        .Add("amount", o => o.Amount)
        .Add("currency", o => o.Currency)
        .Add("status", o => o.Status)
        .Add("created_at", o => o.CreatedAt);
}
