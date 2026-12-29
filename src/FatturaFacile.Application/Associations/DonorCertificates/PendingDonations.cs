// <copyright file="PendingDonations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Reads the donations of a year that have a donor and that no certificate covers.</summary>
public static class PendingDonations
{
    /// <summary>Lists the donations, oldest first.</summary>
    /// <param name="donations">The donations.</param>
    /// <param name="year">The year.</param>
    /// <param name="donorId">The donor, when only one is wanted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The donations still to certify.</returns>
    public static Task<IReadOnlyList<AssociationDonation>> ListAsync(IRepository<AssociationDonation> donations, int year, Guid? donorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(donations);
        return ListCoreAsync(donations, year, donorId, cancellationToken);
    }

    private static async Task<IReadOnlyList<AssociationDonation>> ListCoreAsync(IRepository<AssociationDonation> donations, int year, Guid? donorId, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await donations.ListAsync(
            d => d.CertificateId == null && d.ReceivedOn >= first && d.ReceivedOn <= last,
            cancellationToken).ConfigureAwait(false);
        var open = rows.Where(d => string.Equals(d.Status, "recorded", StringComparison.Ordinal) && d.DonorId is not null && (donorId is null || d.DonorId == donorId));
        return [.. open.OrderBy(d => d.ReceivedOn).ThenBy(d => d.Id)];
    }
}
