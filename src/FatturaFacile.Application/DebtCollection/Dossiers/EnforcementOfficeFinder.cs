// <copyright file="EnforcementOfficeFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Finds the enforcement office that is competent for a debtor: the one chosen, else the one whose postal code range holds the postal code of the debtor.</summary>
/// <param name="offices">The enforcement offices.</param>
public sealed class EnforcementOfficeFinder(IRepository<EnforcementOffice> offices)
{
    /// <summary>Finds the office.</summary>
    /// <param name="officeId">The office chosen by the user, if any.</param>
    /// <param name="postalCode">The postal code of the debtor, if known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The office, or <see langword="null"/> when none covers the postal code.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The chosen office does not exist.</exception>
    public async Task<EnforcementOffice?> FindAsync(Guid? officeId, string? postalCode, CancellationToken cancellationToken)
    {
        if (officeId is { } chosen)
        {
            return await offices.GetByIdAsync(chosen, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.OfficeNotFound();
        }

        if (string.IsNullOrEmpty(postalCode))
        {
            return null;
        }

        var covering = await offices.ListAsync(o => o.PostalCodeFrom != null, cancellationToken).ConfigureAwait(false);
        return covering
            .Where(o => string.CompareOrdinal(o.PostalCodeFrom, postalCode) <= 0 && (o.PostalCodeTo is null || string.CompareOrdinal(o.PostalCodeTo, postalCode) >= 0))
            .OrderByDescending(o => o.PostalCodeFrom, StringComparer.Ordinal)
            .FirstOrDefault();
    }
}
