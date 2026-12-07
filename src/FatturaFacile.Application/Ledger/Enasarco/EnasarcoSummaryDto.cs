// <copyright file="EnasarcoSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The ENASARCO summary of a year, or of one quarter of it: the totals of the principal statements and the same totals by quarter.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter the summary is limited to, if any.</param>
/// <param name="Agents">The number of agents with a statement.</param>
/// <param name="Statements">The number of statements.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Quarters">The totals by quarter.</param>
public sealed record EnasarcoSummaryDto(
    int Year,
    int? Quarter,
    int Agents,
    int Statements,
    EnasarcoTotalsDto Totals,
    IReadOnlyList<EnasarcoQuarterTotalsDto> Quarters)
{
    /// <summary>
    /// Builds the summary of a set of statements.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter the summary is limited to, if any.</param>
    /// <param name="statements">The statements of the year (or the quarter).</param>
    /// <returns>The summary.</returns>
    public static EnasarcoSummaryDto From(int year, int? quarter, IReadOnlyList<EnasarcoPrincipalStatement> statements)
    {
        ArgumentNullException.ThrowIfNull(statements);
        var quarters = statements
            .GroupBy(s => s.Quarter)
            .OrderBy(g => g.Key)
            .Select(g => new EnasarcoQuarterTotalsDto(g.Key, g.Count(), TotalsOf(g.ToList())))
            .ToList();
        return new EnasarcoSummaryDto(year, quarter, statements.Select(s => s.ContactId).Distinct().Count(), statements.Count, TotalsOf(statements), quarters);
    }

    private static EnasarcoTotalsDto TotalsOf(IReadOnlyCollection<EnasarcoPrincipalStatement> rows) => new(
        rows.Sum(s => s.Documents),
        VatSettlementDto.Two(rows.Sum(s => s.Commissions)),
        VatSettlementDto.Two(rows.Sum(s => s.SubjectBase)),
        VatSettlementDto.Two(rows.Sum(s => s.AgentWithheld)),
        VatSettlementDto.Two(rows.Sum(s => s.PrincipalAmount)),
        VatSettlementDto.Two(rows.Sum(s => s.TotalDue)));
}
