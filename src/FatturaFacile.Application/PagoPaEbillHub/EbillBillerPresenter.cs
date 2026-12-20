// <copyright file="EbillBillerPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Builds the biller profiles the API returns, with the name of the company.</summary>
/// <param name="companies">The companies.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EbillBillerPresenter(IRepository<Company> companies, IMapper mapper)
{
    /// <summary>Presents biller profiles.</summary>
    /// <param name="profiles">The biller profiles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The map from the identifier of a biller profile to what is returned.</returns>
    public Task<IReadOnlyDictionary<Guid, EbillBillerDto>> PresentAsync(IReadOnlyCollection<EbillBillerProfile> profiles, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profiles);
        return PresentManyAsync(profiles, cancellationToken);
    }

    /// <summary>Presents one biller profile.</summary>
    /// <param name="profile">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is returned.</returns>
    public Task<EbillBillerDto> PresentAsync(EbillBillerProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return PresentOneAsync(profile, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, EbillBillerDto>> PresentManyAsync(IReadOnlyCollection<EbillBillerProfile> profiles, CancellationToken cancellationToken)
    {
        var ids = profiles.Select(p => p.CompanyId).OfType<Guid>().Distinct().ToList();
        var names = ids.Count == 0
            ? []
            : (await companies.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.LegalName);
        return profiles.ToDictionary(
            p => p.Id,
            p => mapper.Map<EbillBillerDto>(p) with { CompanyName = p.CompanyId is { } id && names.TryGetValue(id, out var name) ? name : null });
    }

    private async Task<EbillBillerDto> PresentOneAsync(EbillBillerProfile profile, CancellationToken cancellationToken)
    {
        var presented = await PresentManyAsync([profile], cancellationToken).ConfigureAwait(false);
        return presented[profile.Id];
    }
}
