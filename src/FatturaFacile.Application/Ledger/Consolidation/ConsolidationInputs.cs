// <copyright file="ConsolidationInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Everything a consolidation run is made from: the group with its policies, the period, the members with their figures and rates, the
/// group account mappings, the intercompany relations, the acquisitions, the dividends and the intragroup transactions.
/// </summary>
/// <param name="Group">The group.</param>
/// <param name="FiscalPeriodId">The fiscal period of the group owner.</param>
/// <param name="YearStart">The first day of the fiscal year.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Members">The members, the parent first.</param>
/// <param name="Mappings">The group account mappings.</param>
/// <param name="Relations">The intercompany relations.</param>
/// <param name="Acquisitions">The acquisitions up to the end of the period.</param>
/// <param name="Dividends">The dividends of the fiscal year between members.</param>
/// <param name="Transactions">The intragroup transactions up to the end of the period between members.</param>
public sealed record ConsolidationInputs(
    ConsolidationGroup Group,
    Guid FiscalPeriodId,
    DateOnly YearStart,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    IReadOnlyList<ConsolidationMemberInput> Members,
    IReadOnlyList<ConsolidationAccountMapping> Mappings,
    IReadOnlyList<RelationInput> Relations,
    IReadOnlyList<AcquisitionInput> Acquisitions,
    IReadOnlyList<IntragroupDividend> Dividends,
    IReadOnlyList<TransactionInput> Transactions);
