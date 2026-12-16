// <copyright file="FindingGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>The columns of the audit trail a client may sort and filter by.</summary>
public static class FindingGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxComplianceFinding> Map { get; } = new GridColumnMap<FxComplianceFinding>()
        .Add("id", f => f.Id)
        .Add("subject_type", f => f.SubjectType)
        .Add("subject_id", f => f.SubjectId)
        .Add("rule", f => f.Rule)
        .Add("status", f => f.Status)
        .Add("blocked", f => f.Blocked)
        .Add("withholding_tax_amount", f => f.WithholdingTaxAmount)
        .Add("created_at", f => f.CreatedAt);
}
