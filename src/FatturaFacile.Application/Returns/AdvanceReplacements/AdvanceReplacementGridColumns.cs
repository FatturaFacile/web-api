// <copyright file="AdvanceReplacementGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// The columns of the advance replacement list a grid request can sort and filter by.
/// </summary>
public static class AdvanceReplacementGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<AdvanceReplacement> Map { get; } = new GridColumnMap<AdvanceReplacement>()
        .Add("id", r => r.Id)
        .Add("replacement_number", r => r.ReplacementNumber)
        .Add("status", r => r.Status)
        .Add("contact_id", r => r.ContactId)
        .Add("customer_return_id", r => r.CustomerReturnId)
        .Add("rma_id", r => r.RmaId)
        .Add("replacement_unit_type", r => r.ReplacementUnitType)
        .Add("shipped_on", r => r.ShippedOn)
        .Add("return_due_on", r => r.ReturnDueOn)
        .Add("created_at", r => r.CreatedAt);
}
