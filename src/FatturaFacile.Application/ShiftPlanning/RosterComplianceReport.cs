// <copyright file="RosterComplianceReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The outcome of checking a shift against the rules: the findings, the supplements and the estimated cost.</summary>
/// <param name="Issues">The findings.</param>
/// <param name="Surcharges">The supplements.</param>
/// <param name="EstimatedLaborCost">The estimated labour cost.</param>
public sealed record RosterComplianceReport(IReadOnlyList<RosterIssue> Issues, RosterSurcharges Surcharges, decimal EstimatedLaborCost)
{
    /// <summary>Gets a value indicating whether a finding refuses the assignment.</summary>
    public bool HasBlocking => Issues.Any(i => i.IsBlocking);

    /// <summary>Creates a report without findings or cost.</summary>
    /// <returns>The empty report.</returns>
    public static RosterComplianceReport Empty() => new([], RosterSurcharges.None(), 0m);

    /// <summary>Lists the findings that refuse the assignment.</summary>
    /// <returns>The blocking findings.</returns>
    public IReadOnlyList<RosterIssue> BlockingIssues() => [.. Issues.Where(i => i.IsBlocking)];

    /// <summary>Lists the findings the planner decides on.</summary>
    /// <returns>The warnings.</returns>
    public IReadOnlyList<RosterIssue> WarningIssues() => [.. Issues.Where(i => !i.IsBlocking)];
}
