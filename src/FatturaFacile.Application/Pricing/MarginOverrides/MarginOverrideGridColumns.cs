// <copyright file="MarginOverrideGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// The columns of the margin override approval grid.
/// </summary>
public static class MarginOverrideGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<MarginOverrideApproval> Map { get; } = new GridColumnMap<MarginOverrideApproval>()
        .Add("id", a => a.Id)
        .Add("document_type", a => a.DocumentType)
        .Add("document_id", a => a.DocumentId)
        .Add("calculated_margin_percent", a => a.CalculatedMarginPercent)
        .Add("threshold_percent", a => a.ThresholdPercent)
        .Add("approved_by_user_id", a => a.ApprovedByUserId)
        .Add("approved_at", a => a.ApprovedAt);
}
