// <copyright file="EnasarcoContribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The ENASARCO contribution of the commissions of a quarter.
/// </summary>
/// <param name="SubjectBase">The commissions that are subject to the contribution (up to the annual ceiling).</param>
/// <param name="AgentWithheld">The contribution withheld from the agent.</param>
/// <param name="PrincipalAmount">The contribution the principal bears.</param>
/// <param name="TotalDue">The total contribution due to the foundation.</param>
public sealed record EnasarcoContribution(decimal SubjectBase, decimal AgentWithheld, decimal PrincipalAmount, decimal TotalDue)
{
    private const int Decimals = 2;

    /// <summary>
    /// Calculates the contribution of the commissions of a quarter: the part of the commissions that fits under the annual
    /// ceiling (after what was already subject to the contribution in the year) times the rate; the agent bears its share, the
    /// principal the rest.
    /// </summary>
    /// <param name="commissions">The commissions of the quarter (a credit note makes them smaller).</param>
    /// <param name="subjectBefore">The commissions of the earlier quarters of the year that were subject to the contribution.</param>
    /// <param name="parameter">The parameters of the year and the agent type.</param>
    /// <returns>The contribution.</returns>
    public static EnasarcoContribution Calculate(decimal commissions, decimal subjectBefore, EnasarcoParameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        var room = Math.Max(0m, parameter.AnnualCeiling - subjectBefore);
        var subject = Math.Round(Math.Clamp(commissions, 0m, room), Decimals, MidpointRounding.AwayFromZero);
        var total = Math.Round(subject * parameter.RatePercent / 100m, Decimals, MidpointRounding.AwayFromZero);
        var agent = Math.Round(total * parameter.AgentSharePercent / 100m, Decimals, MidpointRounding.AwayFromZero);
        return new EnasarcoContribution(subject, agent, total - agent, total);
    }
}
