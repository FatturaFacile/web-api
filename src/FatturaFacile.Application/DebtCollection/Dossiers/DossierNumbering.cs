// <copyright file="DossierNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Numbers the enforcement dossiers "BB-yyyy-nnnnn", one sequence per year and company.</summary>
/// <param name="dossiers">The dossiers.</param>
public sealed class DossierNumbering(IRepository<DunningDossier> dossiers)
{
    /// <summary>Takes the next number of a year.</summary>
    /// <param name="year">The year of the dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1310:Specify StringComparison for correctness", Justification = "The expression is translated to SQL by EF Core.")]
    public async Task<string> NextAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = "BB-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var existing = await dossiers.ListAsync(d => d.Number.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var last = existing
            .Select(d => int.TryParse(d.Number.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) ? sequence : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (last + 1).ToString("D5", CultureInfo.InvariantCulture);
    }
}
