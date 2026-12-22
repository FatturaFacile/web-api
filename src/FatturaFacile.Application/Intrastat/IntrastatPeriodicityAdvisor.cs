// <copyright file="IntrastatPeriodicityAdvisor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Tells whether a company can declare its sales every quarter or has to declare them every month: the declarations are quarterly when
/// the sales declared in each of the four quarters before stayed below the threshold.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="lines">The lines.</param>
public sealed class IntrastatPeriodicityAdvisor(IRepository<IntrastatDeclaration> declarations, IRepository<IntrastatDeclarationLine> lines)
{
    /// <summary>The amount of the sales of a quarter from which the declarations have to be monthly, in euro.</summary>
    public const long ThresholdEur = 50_000;

    /// <summary>The quarters that are looked at.</summary>
    public const int QuartersLookedAt = 4;

    private const string Below = "below_threshold";
    private const string Exceeded = "threshold_exceeded";

    /// <summary>Advises the periodicity from a quarter on.</summary>
    /// <param name="year">The year of the quarter.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advice.</returns>
    public Task<IntrastatPeriodicityAdviceDto> AdviseAsync(int year, int quarter, CancellationToken cancellationToken) =>
        AdviseCoreAsync(year, quarter, cancellationToken);

    private static IReadOnlyList<(int Year, int Quarter)> QuartersBefore(int year, int quarter)
    {
        var result = new List<(int, int)>();
        var index = (year * 4) + (quarter - 1) - QuartersLookedAt;
        for (var step = 0; step < QuartersLookedAt; step++)
        {
            result.Add((index / 4, (index % 4) + 1));
            index++;
        }

        return result;
    }

    private static int QuarterOf(IntrastatDeclaration declaration) =>
        string.Equals(declaration.Periodicity, IntrastatPeriodicities.Quarterly, StringComparison.Ordinal)
            ? declaration.Period
            : ((declaration.Period - 1) / 3) + 1;

    private static long Signed(IntrastatDeclarationLine line) =>
        string.Equals(line.Sign, "-", StringComparison.Ordinal) ? -(line.AmountEur ?? 0) : line.AmountEur ?? 0;

    private async Task<IntrastatPeriodicityAdviceDto> AdviseCoreAsync(int year, int quarter, CancellationToken cancellationToken)
    {
        var window = QuartersBefore(year, quarter);
        var first = window[0].Year;
        var found = await declarations.ListAsync(
            d => d.Flow == IntrastatFlows.Sales && d.Year >= first && d.Year <= year,
            cancellationToken).ConfigureAwait(false);
        var wanted = found.Where(d => window.Contains((d.Year, QuarterOf(d)))).ToList();
        var ids = wanted.ConvertAll(d => d.Id);
        var rows = ids.Count == 0
            ? []
            : await lines.ListAsync(l => ids.Contains(l.DeclarationId), cancellationToken).ConfigureAwait(false);
        var totals = window
            .Select(w => new IntrastatQuarterTotalDto(
                w.Year,
                w.Quarter,
                wanted.Where(d => d.Year == w.Year && QuarterOf(d) == w.Quarter).Sum(d => rows.Where(l => l.DeclarationId == d.Id).Sum(Signed))))
            .ToList();
        var exceeded = totals.Exists(t => t.TotalEur >= ThresholdEur);
        return new IntrastatPeriodicityAdviceDto(
            year,
            quarter,
            exceeded ? IntrastatPeriodicities.Monthly : IntrastatPeriodicities.Quarterly,
            ThresholdEur,
            exceeded ? Exceeded : Below,
            totals);
    }
}
