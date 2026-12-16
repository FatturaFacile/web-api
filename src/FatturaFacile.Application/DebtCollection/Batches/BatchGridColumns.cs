// <copyright file="BatchGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>The columns of the list of batches.</summary>
public static class BatchGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DunningBatch> Map { get; } = new GridColumnMap<DunningBatch>()
        .Add("id", b => b.Id)
        .Add("channel", b => b.Channel)
        .Add("status", b => b.Status)
        .Add("total", b => b.Total)
        .Add("sent", b => b.Sent)
        .Add("failed", b => b.Failed)
        .Add("started_at", b => b.StartedAt)
        .Add("completed_at", b => b.CompletedAt)
        .Add("created_at", b => b.CreatedAt);
}
