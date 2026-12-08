// <copyright file="ItalianVatProRataProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// Gives the pro-rata percentage in force for a year (Laravel "ProRataService::percentageFor"): the definitive one when the year
/// is closed, else the provisional one, else the one of the previous year, else 100.
/// </summary>
/// <param name="rates">The pro-rata repository.</param>
public sealed class ItalianVatProRataProvider(IRepository<ItalianVatProRataRate> rates)
{
    private const int FullDeduction = 100;

    /// <summary>Gets the percentage in force.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The percentage.</returns>
    public async Task<int> PercentageForAsync(int year, CancellationToken cancellationToken)
    {
        var found = await rates.ListAsync(r => r.Year == year || r.Year == year - 1, cancellationToken).ConfigureAwait(false);
        var current = found.FirstOrDefault(r => r.Year == year);
        if (current is not null)
        {
            return current is { IsDefinitive: true, DefinitivePercentage: { } closed } ? closed : current.ProvisionalPercentage;
        }

        var previous = found.FirstOrDefault(r => r.Year == year - 1);
        return previous is null ? FullDeduction : previous.DefinitivePercentage ?? previous.ProvisionalPercentage;
    }
}
