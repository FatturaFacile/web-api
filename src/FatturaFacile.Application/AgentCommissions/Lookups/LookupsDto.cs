// <copyright file="LookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Lookups;

/// <summary>
/// The enumerations of the module as value lists. The labels are not served here: the frontend resolves them from the
/// translation dictionary of the API.
/// </summary>
/// <param name="AgentTypes">The contractual types of an agent.</param>
/// <param name="FiscalRegimes">The fiscal regimes.</param>
/// <param name="EnasarcoMandates">The Enasarco mandates.</param>
/// <param name="AccrualBases">The accrual bases.</param>
/// <param name="RateTypes">The kinds of rule.</param>
/// <param name="SplitModes">The split modes of a parent agent.</param>
/// <param name="SettlementChannels">The ways commissions are paid.</param>
/// <param name="PeriodTypes">The kinds of statement period.</param>
/// <param name="StatementStatuses">The statuses of a statement.</param>
/// <param name="EntryStatuses">The statuses of a ledger entry.</param>
public sealed record LookupsDto(
    IReadOnlyList<string> AgentTypes,
    IReadOnlyList<string> FiscalRegimes,
    IReadOnlyList<string> EnasarcoMandates,
    IReadOnlyList<string> AccrualBases,
    IReadOnlyList<string> RateTypes,
    IReadOnlyList<string> SplitModes,
    IReadOnlyList<string> SettlementChannels,
    IReadOnlyList<string> PeriodTypes,
    IReadOnlyList<string> StatementStatuses,
    IReadOnlyList<string> EntryStatuses);
