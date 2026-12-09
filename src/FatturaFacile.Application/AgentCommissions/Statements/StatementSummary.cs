// <copyright file="StatementSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// The totals and the fiscal figures of a statement of a period (the summary returned by the Laravel "StatementService::compute").
/// </summary>
/// <param name="AgentProfileId">The agent.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Currency">The currency of the first line, "EUR" without lines.</param>
/// <param name="LinesCount">The number of lines.</param>
/// <param name="BaseTotal">The net amount of the direct lines.</param>
/// <param name="OwnCommissionTotal">The direct commissions.</param>
/// <param name="OverrideCommissionTotal">The commissions from sub-agents.</param>
/// <param name="ClawbackTotal">The reversals and credit notes: the negative lines.</param>
/// <param name="GrossCommission">The gross commissions.</param>
/// <param name="Fiscal">The fiscal figures of the settlement.</param>
/// <param name="NetPayable">The net cash due to the agent.</param>
/// <param name="BlockedAmount">The commission that waits for a reconciled collection.</param>
public sealed record StatementSummary(
    Guid AgentProfileId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Currency,
    int LinesCount,
    decimal BaseTotal,
    decimal OwnCommissionTotal,
    decimal OverrideCommissionTotal,
    decimal ClawbackTotal,
    decimal GrossCommission,
    FiscalFigures Fiscal,
    decimal NetPayable,
    decimal BlockedAmount);
