// <copyright file="TimeAndMaterialsPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The draft of a time and materials invoice before anything is created.</summary>
/// <param name="Lines">The lines, with the rows they bill.</param>
/// <param name="HoursTotal">The hours billed.</param>
/// <param name="LabourTotal">The labour billed.</param>
/// <param name="CostsTotal">The costs recharged, before the markup.</param>
/// <param name="MarkupTotal">The markup on the recharged costs.</param>
/// <param name="BillableTotal">The total of the draft.</param>
/// <param name="CappedOut">The amount lost to the cap.</param>
public sealed record TimeAndMaterialsPlan(
    IReadOnlyList<PlanLine> Lines,
    decimal HoursTotal,
    decimal LabourTotal,
    decimal CostsTotal,
    decimal MarkupTotal,
    decimal BillableTotal,
    decimal CappedOut)
{
    /// <summary>Describes the plan to the caller.</summary>
    /// <returns>The preview.</returns>
    public TimeAndMaterialsPreviewDto ToPreview() => new()
    {
        Lines = [.. Lines.Select(l => l.Line)],
        HoursTotal = HoursTotal,
        LabourTotal = LabourTotal,
        CostsTotal = CostsTotal,
        MarkupTotal = MarkupTotal,
        BillableTotal = BillableTotal,
        CappedOut = CappedOut,
        RetainerCoveredHours = 0m,
    };
}
