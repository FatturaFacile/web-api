// <copyright file="PaymentBatchGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// The columns of the payment batches a grid may filter, sort and list.
/// </summary>
public static class PaymentBatchGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<PaymentBatch> Map { get; } = new GridColumnMap<PaymentBatch>()
        .Add("id", b => b.Id)
        .Add("bank_account_id", b => b.BankAccountId)
        .Add("batch_reference", b => b.BatchReference)
        .Add("payment_method", b => b.PaymentMethod)
        .Add("format", b => b.Format)
        .Add("execution_date", b => b.ExecutionDate)
        .Add("total_amount", b => b.TotalAmount)
        .Add("currency", b => b.Currency)
        .Add("item_count", b => b.ItemCount)
        .Add("status", b => b.Status)
        .Add("created_at", b => b.CreatedAt);
}
