// <copyright file="NoticeGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>The columns of the list of notices.</summary>
public static class NoticeGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DunningNotice> Map { get; } = new GridColumnMap<DunningNotice>()
        .Add("id", n => n.Id)
        .Add("number", n => n.Number)
        .Add("kind", n => n.Kind)
        .Add("level", n => n.Level)
        .Add("customer_id", n => n.CustomerId)
        .Add("jurisdiction", n => n.Jurisdiction)
        .Add("currency", n => n.Currency)
        .Add("principal", n => n.Principal)
        .Add("interest", n => n.Interest)
        .Add("fee", n => n.Fee)
        .Add("total", n => n.Total)
        .Add("issued_on", n => n.IssuedOn)
        .Add("new_due_date", n => n.NewDueDate)
        .Add("channel", n => n.Channel)
        .Add("status", n => n.Status)
        .Add("batch_id", n => n.BatchId)
        .Add("sent_at", n => n.SentAt)
        .Add("created_at", n => n.CreatedAt);
}
