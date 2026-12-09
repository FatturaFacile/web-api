// <copyright file="ParentSplit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The commission of a line split between a sub-agent and its parent.
/// </summary>
/// <param name="Primary">The commission of the sub-agent.</param>
/// <param name="Override">The commission of the parent.</param>
public readonly record struct ParentSplit(decimal Primary, decimal Override)
{
    /// <summary>
    /// Splits the commission of a line. With the share mode the parent keeps a percentage of the commission of the sub-agent;
    /// with any other mode the parent earns a percentage of the base on top of it.
    /// </summary>
    /// <param name="mode">The split mode of the sub-agent, one of <see cref="SplitModes"/>.</param>
    /// <param name="value">The percentage of the parent.</param>
    /// <param name="commission">The commission of the line.</param>
    /// <param name="baseAmount">The net amount of the line.</param>
    /// <returns>The commissions of the sub-agent and of the parent.</returns>
    public static ParentSplit Of(string? mode, decimal value, decimal commission, decimal baseAmount)
    {
        if (string.Equals(mode, SplitModes.ShareOfCommission, StringComparison.Ordinal))
        {
            var share = CommissionMath.PercentOf(commission, value);
            return new ParentSplit(commission - share, share);
        }

        return new ParentSplit(commission, CommissionMath.PercentOf(baseAmount, value));
    }
}
