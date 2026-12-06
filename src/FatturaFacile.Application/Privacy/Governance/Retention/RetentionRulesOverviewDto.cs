// <copyright file="RetentionRulesOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// The retention rules of the tenant with the latest purge runs.
/// </summary>
/// <param name="Rules">The rules, by module code.</param>
/// <param name="RecentRuns">The ten latest runs, newest first.</param>
public sealed record RetentionRulesOverviewDto(IReadOnlyList<DataRetentionRuleDto> Rules, IReadOnlyList<RetentionRunLogDto> RecentRuns);
