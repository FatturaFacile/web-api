// <copyright file="ClmObligationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// The columns of the obligation grid.
/// </summary>
public static class ClmObligationGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ClmContractObligation> Map { get; } = new GridColumnMap<ClmContractObligation>()
        .Add("id", o => o.Id)
        .Add("contract_id", o => o.ContractId)
        .Add("title", o => o.Title)
        .Add("obligation_type", o => o.ObligationType)
        .Add("owner_user_id", o => o.OwnerUserId)
        .Add("due_date", o => o.DueDate)
        .Add("status", o => o.Status)
        .Add("completed_at", o => o.CompletedAt)
        .Add("created_at", o => o.CreatedAt);
}
