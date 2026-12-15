// <copyright file="RemittanceGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>The grid columns of the remittances.</summary>
public static class RemittanceGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<CollectionRemittanceBatch> Map { get; } = new GridColumnMap<CollectionRemittanceBatch>()
        .Add("id", e => e.Id)
        .Add("batch_number", e => e.BatchNumber)
        .Add("batch_type", e => e.BatchType)
        .Add("accounting_mode", e => e.AccountingMode)
        .Add("status", e => e.Status)
        .Add("currency", e => e.Currency)
        .Add("remittance_date", e => e.RemittanceDate)
        .Add("execution_date", e => e.ExecutionDate)
        .Add("total_amount", e => e.TotalAmount)
        .Add("created_at", e => e.CreatedAt);
}
