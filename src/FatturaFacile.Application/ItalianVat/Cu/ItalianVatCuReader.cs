// <copyright file="ItalianVatCuReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Reads the certifications of a year in the order of the list and of the telematic file.
/// </summary>
/// <param name="certifications">The certification repository.</param>
public sealed class ItalianVatCuReader(IRepository<ItalianVatCuCertification> certifications)
{
    /// <summary>Lists the certifications by recipient name and reason.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certifications (not tracked).</returns>
    public async Task<IReadOnlyList<ItalianVatCuCertification>> ListAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await certifications.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.RecipientName, StringComparer.OrdinalIgnoreCase).ThenBy(c => c.ReasonCode, StringComparer.Ordinal)];
    }
}
