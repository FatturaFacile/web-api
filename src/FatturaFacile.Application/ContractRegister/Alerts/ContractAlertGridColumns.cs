// <copyright file="ContractAlertGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractRegister;

namespace FatturaFacile.Application.ContractRegister.Alerts;

/// <summary>
/// The columns of the contract alert grid.
/// </summary>
public static class ContractAlertGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<ContractAlert> Map { get; } = new GridColumnMap<ContractAlert>()
        .Add("id", a => a.Id)
        .Add("contract_kind", a => a.ContractKind)
        .Add("contract_id", a => a.ContractId)
        .Add("alert_type", a => a.AlertType)
        .Add("due_on", a => a.DueOn)
        .Add("status", a => a.Status)
        .Add("acknowledged_at", a => a.AcknowledgedAt)
        .Add("created_at", a => a.CreatedAt);
}
