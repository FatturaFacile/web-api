// <copyright file="RatingBandCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Keeps the rating bands of a company consistent: no two bands share a code or a score.</summary>
/// <param name="bands">The bands.</param>
public sealed class RatingBandCatalogue(IRepository<CreditRatingBand> bands)
{
    /// <summary>Refuses a band whose code or score range collides with another band.</summary>
    /// <param name="band">The band as it will be saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the band is consistent.</returns>
    /// <exception cref="FieldRuleViolationException">The score range or the code is used by another band.</exception>
    public Task EnsureConsistentAsync(CreditRatingBand band, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(band);
        return CheckAsync(band, cancellationToken);
    }

    private async Task CheckAsync(CreditRatingBand band, CancellationToken cancellationToken)
    {
        var id = band.Id;
        var others = await bands.ListAsync(b => b.Id != id, cancellationToken).ConfigureAwait(false);
        if (others.Any(o => o.MinScore <= band.MaxScore && o.MaxScore >= band.MinScore))
        {
            throw CreditManagementErrors.BandOverlap();
        }

        if (others.Any(o => string.Equals(o.Code, band.Code, StringComparison.Ordinal)))
        {
            throw CreditManagementErrors.BandCodeTaken();
        }
    }
}
