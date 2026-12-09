// <copyright file="StatementPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// What a statement of an agent for a period would contain, without saving anything. The fiscal figures start from a blank
/// yearly balance, like the Laravel preview.
/// </summary>
/// <param name="AgentProfileId">The agent.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Currency">The currency.</param>
/// <param name="LinesCount">The number of lines.</param>
/// <param name="BaseTotal">The net amount of the direct lines, as text with two decimals.</param>
/// <param name="OwnCommissionTotal">The direct commissions, as text with two decimals.</param>
/// <param name="OverrideCommissionTotal">The commissions from sub-agents, as text with two decimals.</param>
/// <param name="ClawbackTotal">The reversals and credit notes, as text with two decimals.</param>
/// <param name="GrossCommission">The gross commissions, as text with two decimals.</param>
/// <param name="Fiscal">The fiscal figures of the settlement.</param>
/// <param name="NetPayable">The net cash due to the agent, as text with two decimals.</param>
/// <param name="BlockedAmount">The commission that waits for a reconciled collection, as text with two decimals.</param>
public sealed record StatementPreviewDto(
    Guid AgentProfileId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Currency,
    int LinesCount,
    string BaseTotal,
    string OwnCommissionTotal,
    string OverrideCommissionTotal,
    string ClawbackTotal,
    string GrossCommission,
    FiscalFiguresDto Fiscal,
    string NetPayable,
    string BlockedAmount)
{
    /// <summary>Builds the answer for a summary.</summary>
    /// <param name="summary">The summary.</param>
    /// <returns>The answer.</returns>
    public static StatementPreviewDto From(StatementSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        return new StatementPreviewDto(
            summary.AgentProfileId,
            summary.PeriodStart,
            summary.PeriodEnd,
            summary.Currency,
            summary.LinesCount,
            Money(summary.BaseTotal),
            Money(summary.OwnCommissionTotal),
            Money(summary.OverrideCommissionTotal),
            Money(summary.ClawbackTotal),
            Money(summary.GrossCommission),
            FiscalFiguresDto.From(summary.Fiscal),
            Money(summary.NetPayable),
            Money(summary.BlockedAmount));
    }

    private static string Money(decimal value) => DecimalText.Format(value, DecimalText.AmountScale);
}
