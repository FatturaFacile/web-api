// <copyright file="ReceivableCollectionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>The grid columns of the collections.</summary>
public static class ReceivableCollectionGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ReceivableCollection> Map { get; } = new GridColumnMap<ReceivableCollection>()
        .Add("id", c => c.Id)
        .Add("customer_id", c => c.CustomerId)
        .Add("invoice_id", c => c.InvoiceId)
        .Add("expected_amount", c => c.ExpectedAmount)
        .Add("collected_amount", c => c.CollectedAmount)
        .Add("due_date", c => c.DueDate)
        .Add("payment_method", c => c.PaymentMethod)
        .Add("status", c => c.Status)
        .Add("aging_bucket", c => c.AgingBucket)
        .Add("dunning_level", c => c.DunningLevel)
        .Add("created_at", c => c.CreatedAt);
}
