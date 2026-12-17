// <copyright file="ChangeOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The grid columns.</summary>
public static class ChangeOrderListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ChangeOrder> Columns { get; } = new GridColumnMap<ChangeOrder>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("priority", x => x.Priority)
        .Add("change_type", x => x.ChangeType)
        .Add("workflow_stage", x => x.WorkflowStage)
        .Add("effective_date", x => x.EffectiveDate)
        .Add("created_at", x => x.CreatedAt);
}
