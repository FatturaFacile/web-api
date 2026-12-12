// <copyright file="RmaSettlementPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The computed settlement of an inspected return: the refund of every line net of the restocking fee, the totals, the fiscal advice and the
/// proportional commission clawback. The same plan is previewed in the workbench and executed by the settlement.
/// </summary>
/// <param name="Lines">The lines.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Fiscal">The fiscal advice.</param>
/// <param name="Clawbacks">The clawbacks.</param>
public sealed record RmaSettlementPlanDto(
    IReadOnlyList<RmaSettlementLineDto> Lines,
    RmaSettlementTotalsDto Totals,
    RmaFiscalAdvice Fiscal,
    RmaClawbackDto Clawbacks);
