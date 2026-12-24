// <copyright file="IntrastatGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Generates the lines of a declaration from the invoices of its period and the INTRASTAT profiles of the products.</summary>
/// <param name="reader">The reader of the invoices.</param>
/// <param name="profiles">The INTRASTAT profiles of the products.</param>
/// <param name="clock">The clock.</param>
public sealed class IntrastatGenerator(IntrastatSourceReader reader, IRepository<IntrastatProductProfile> profiles, IDateTimeProvider clock)
{
    /// <summary>Gets the first and last day of a period.</summary>
    /// <param name="year">The year.</param>
    /// <param name="periodicity">The periodicity.</param>
    /// <param name="period">The month or quarter.</param>
    /// <returns>The first and the last day.</returns>
    public static (DateOnly From, DateOnly To) WindowOf(int year, string periodicity, int period)
    {
        var quarterly = string.Equals(periodicity, IntrastatPeriodicities.Quarterly, StringComparison.Ordinal);
        var from = new DateOnly(year, quarterly ? ((period - 1) * 3) + 1 : period, 1);
        return (from, from.AddMonths(quarterly ? 3 : 1).AddDays(-1));
    }

    /// <summary>Generates the lines of a period.</summary>
    /// <param name="declaration">The declaration that is generated; its flow, year, periodicity and period tell what to read.</param>
    /// <param name="unclassifiedAs">What a row without a CN8 code is declared as; the row is skipped when <see langword="null"/>.</param>
    /// <param name="defaults">The values to use when the documents do not tell.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and the report.</returns>
    public Task<IntrastatGeneration> GenerateAsync(IntrastatDeclaration declaration, string? unclassifiedAs, IntrastatLineDefaults defaults, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(defaults);
        return GenerateCoreAsync(declaration, unclassifiedAs, defaults, cancellationToken);
    }

    private async Task<IntrastatGeneration> GenerateCoreAsync(IntrastatDeclaration declaration, string? unclassifiedAs, IntrastatLineDefaults defaults, CancellationToken cancellationToken)
    {
        var (from, to) = WindowOf(declaration.Year, declaration.Periodicity, declaration.Period);
        var batch = await reader.ReadAsync(declaration.Flow, from, to, cancellationToken).ConfigureAwait(false);
        var known = (await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.ProductId)
            .ToDictionary(g => g.Key, g => g.OrderBy(p => p.Id).First());
        var statistical = IntrastatRules.RequiresStatisticalData(declaration.Flow, declaration.Periodicity, declaration.IncludesStatisticalData, declaration.HasAnnualFlowsAbove20Million);
        var build = IntrastatLineBuilder.Build(batch.Lines, declaration.Periodicity, unclassifiedAs, defaults, known, statistical, declaration.HasAnnualFlowsAbove20Million);
        var report = new IntrastatGenerationReport(clock.UtcNow, from, to, batch.Documents, batch.Lines.Count, build.Lines.Count, build.Skipped, build.Warnings);
        return new IntrastatGeneration(build.Lines, report);
    }
}
