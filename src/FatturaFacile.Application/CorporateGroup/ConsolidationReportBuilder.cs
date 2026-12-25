// <copyright file="ConsolidationReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CorporateGroup;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Builds the report of a stored run.</summary>
public static class ConsolidationReportBuilder
{
    /// <summary>Builds the report.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="run">The run.</param>
    /// <param name="lines">The accounts of the run.</param>
    /// <param name="eliminations">The eliminations of the run.</param>
    /// <returns>The report.</returns>
    public static ConsolidationReportDto Build(
        IMapper mapper,
        CorporateConsolidationRun run,
        IEnumerable<CorporateConsolidationLine> lines,
        IEnumerable<CorporateConsolidationElimination> eliminations)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(eliminations);
        var accounts = mapper.Map<IReadOnlyList<ConsolidationAccountDto>>(lines.OrderBy(l => l.AccountCode, StringComparer.Ordinal).ToList());
        var summary = mapper.Map<ConsolidationRunDto>(run).Summary;
        return new ConsolidationReportDto
        {
            Run = mapper.Map<ConsolidationRunHeaderDto>(run),
            TrialBalance = new ConsolidationTrialBalanceDto
            {
                Accounts = accounts,
                TotalDebit = accounts.Sum(a => a.ConsolidatedDebit),
                TotalCredit = accounts.Sum(a => a.ConsolidatedCredit),
            },
            Eliminations = mapper.Map<IReadOnlyList<ConsolidationEliminationDto>>(eliminations.OrderBy(e => e.Id).ToList()),
            IncomeStatement = summary.IncomeStatement,
            BalanceSheet = summary.BalanceSheet,
        };
    }
}
