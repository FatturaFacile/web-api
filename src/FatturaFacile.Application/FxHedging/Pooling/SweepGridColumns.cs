// <copyright file="SweepGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The columns of the sweep journal that the grid can sort and filter.</summary>
public static class SweepGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<FxCashPoolSweep> Map { get; } = new GridColumnMap<FxCashPoolSweep>()
        .Add("id", s => s.Id)
        .Add("participant_id", s => s.ParticipantId)
        .Add("sweep_date", s => s.SweepDate)
        .Add("status", s => s.Status)
        .Add("direction", s => s.Direction)
        .Add("transfer_amount", s => s.TransferAmount)
        .Add("safe_harbour_status", s => s.SafeHarbourStatus)
        .Add("created_at", s => s.CreatedAt);
}
