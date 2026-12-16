// <copyright file="DisputePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Builds the answers of the disputes with the name of their customer.</summary>
/// <param name="source">The customer reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DisputePresenter(CustomerScoringSource source, IMapper mapper)
{
    /// <summary>Builds the answers of disputes.</summary>
    /// <param name="items">The disputes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disputes in the same order.</returns>
    public Task<IReadOnlyList<DisputeDto>> ListAsync(IReadOnlyCollection<CreditDispute> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ListCoreAsync(items, cancellationToken);
    }

    /// <summary>Builds the answer of a dispute.</summary>
    /// <param name="dispute">The dispute.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dispute with the name of its customer.</returns>
    public async Task<DisputeDto> PresentAsync(CreditDispute dispute, CancellationToken cancellationToken) =>
        (await ListAsync([dispute], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<DisputeDto>> ListCoreAsync(IReadOnlyCollection<CreditDispute> items, CancellationToken cancellationToken)
    {
        var names = await source.NamesAsync([.. items.Select(d => d.CustomerId).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. items.Select(d => mapper.Map<DisputeDto>(d) with { CustomerName = names.GetValueOrDefault(d.CustomerId) })];
    }
}
